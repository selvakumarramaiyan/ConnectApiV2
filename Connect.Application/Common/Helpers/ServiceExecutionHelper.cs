using Connect.Application.Common.Models;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Globalization;
using System.Reflection;

namespace Connect.Application.Common.Helpers
{
    public static class ServiceExecutionHelper
    {
        public static List<T> ConvertToList<T>(DataTable table) where T : new()
        {
            ArgumentNullException.ThrowIfNull(table);

            var properties = typeof(T)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanWrite && p.GetIndexParameters().Length == 0)
                .ToArray();

            var columnMappings = properties
                .Select(property => new
                {
                    Property = property,
                    Column = table.Columns
                        .Cast<DataColumn>()
                        .FirstOrDefault(column =>
                            string.Equals(
                                column.ColumnName,
                                property.Name,
                                StringComparison.OrdinalIgnoreCase))
                })
                .Where(mapping => mapping.Column != null)
                .ToArray();

            var result = new List<T>(table.Rows.Count);

            foreach (DataRow row in table.Rows)
            {
                var item = new T();

                foreach (var mapping in columnMappings)
                {
                    var value = row[mapping.Column!];

                    if (value == DBNull.Value)
                        continue;

                    var propertyType = Nullable.GetUnderlyingType(
                        mapping.Property.PropertyType)
                        ?? mapping.Property.PropertyType;

                    object convertedValue;

                    if (propertyType == typeof(DateOnly))
                    {
                        convertedValue = value switch
                        {
                            DateOnly date => date,
                            DateTime dateTime => DateOnly.FromDateTime(dateTime),
                            _ => DateOnly.Parse(
                                Convert.ToString(value, CultureInfo.InvariantCulture)!,
                                CultureInfo.InvariantCulture)
                        };
                    }
                    else if (propertyType == typeof(TimeOnly))
                    {
                        convertedValue = value switch
                        {
                            TimeOnly time => time,
                            TimeSpan timeSpan => TimeOnly.FromTimeSpan(timeSpan),
                            DateTime dateTime => TimeOnly.FromDateTime(dateTime),
                            _ => TimeOnly.Parse(
                                Convert.ToString(value, CultureInfo.InvariantCulture)!,
                                CultureInfo.InvariantCulture)
                        };
                    }
                    else if (propertyType == typeof(Guid))
                    {
                        convertedValue = value is Guid guid
                            ? guid
                            : Guid.Parse(value.ToString()!);
                    }
                    else if (propertyType.IsEnum)
                    {
                        convertedValue = value is string text
                            ? Enum.Parse(propertyType, text, true)
                            : Enum.ToObject(propertyType, value);
                    }
                    else if (propertyType.IsInstanceOfType(value))
                    {
                        convertedValue = value;
                    }
                    else
                    {
                        convertedValue = Convert.ChangeType(
                            value,
                            propertyType,
                            CultureInfo.InvariantCulture);
                    }

                    mapping.Property.SetValue(item, convertedValue);
                }

                result.Add(item);
            }

            return result;
        }

        public static async Task<ServiceResultInfo<T>> ExecuteServiceCallAsync<T>(
            Func<CancellationToken, Task<T>> dbCall,
            Func<T, ServiceResultInfo<T>> resultHandler,
            ILogger logger,
            string operationName,
            object? logContext = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dbCall);
            ArgumentNullException.ThrowIfNull(resultHandler);
            ArgumentNullException.ThrowIfNull(logger);
            ArgumentException.ThrowIfNullOrWhiteSpace(operationName);

            logger.LogInformation(
                "STEP:[1] | {Operation} | Service execution started. Context: {@Context}",
                operationName,
                logContext);

            cancellationToken.ThrowIfCancellationRequested();

            var result = await dbCall(cancellationToken);

            logger.LogInformation(
                "STEP:[2] | {Operation} | Repository execution completed.",
                operationName);

            var response = resultHandler(result);

            if (response.Success)
            {
                logger.LogInformation(
                    "STEP:[3] | {Operation} | Service execution completed successfully.",
                    operationName);
            }
            else
            {
                logger.LogWarning(
                    "STEP:[3] | {Operation} | Service execution returned a failure. StatusCode: {StatusCode}",
                    operationName,
                    response.StatusCode);
            }

            return response;
        }
    }
}
