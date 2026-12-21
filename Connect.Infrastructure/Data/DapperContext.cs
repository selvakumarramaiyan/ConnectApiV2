using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.Common;

namespace Connect.Infrastructure.Data
{
    public sealed class DapperContext
    {
        private readonly string _connectionString;

        public DapperContext(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is not configured.");
        }

        // Create SQL Connection
        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Multiple Records
        public async Task<IEnumerable<T>> ExecuteStoredProcedureAsync<T>(
            string procedureName,
            object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            using var connection = CreateConnection();

            var command = new CommandDefinition(
                commandText: procedureName,
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken);

            return await connection.QueryAsync<T>(command);
        }

        // Single Record
        public async Task<T?> ExecuteStoredProcedureSingleAsync<T>(
            string procedureName,
            object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            using var connection = CreateConnection();

            var command = new CommandDefinition(
                commandText: procedureName,
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<T>(command);
        }

        // Insert / Update / Delete
        public async Task<int> ExecuteStoredProcedureNonQueryAsync(
            string procedureName,
            object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            using var connection = CreateConnection();

            var command = new CommandDefinition(
                commandText: procedureName,
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }

        // Multiple Result Sets - DataSet
        public async Task<DataSet> ExecuteStoredProcedureDataSetAsync(string procedureName, 
            object? parameters = null, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(procedureName);
            using var connection = new SqlConnection(_connectionString);

            var command = new CommandDefinition(
                commandText: procedureName,
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken);

            using var reader = (DbDataReader)
                await connection.ExecuteReaderAsync(command);

            var dataSet = new DataSet();
            var tableIndex = 0;

            do
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (reader.FieldCount == 0)
                    continue;

                var dataTable = new DataTable($"Table{tableIndex}");

                for (var i = 0; i < reader.FieldCount; i++)
                {
                    var columnName = reader.GetName(i);

                    if (string.IsNullOrWhiteSpace(columnName))
                        columnName = $"Column{i}";

                    var originalName = columnName;
                    var suffix = 1;

                    while (dataTable.Columns.Contains(columnName))
                    {
                        columnName = $"{originalName}_{suffix++}";
                    }

                    var columnType = reader.GetFieldType(i);
                    dataTable.Columns.Add(columnName, Nullable.GetUnderlyingType(columnType) ?? columnType);
                }

                while (await reader.ReadAsync(cancellationToken))
                {
                    var values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    dataTable.Rows.Add(values);
                }

                dataSet.Tables.Add(dataTable);
                tableIndex++;

            } while (await reader.NextResultAsync(cancellationToken));

            return dataSet;
        }

        // 5. Single Result Set - DataTable
        public async Task<DataTable> ExecuteStoredProcedureDataTableAsync(string procedureName, 
            object? parameters = null, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(procedureName);
            using var connection = CreateConnection();

            var command = new CommandDefinition(
                commandText: procedureName,
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken);

            // Execute stored procedure asynchronously
            using var reader = (DbDataReader)
                await connection.ExecuteReaderAsync(command);

            var dataTable = new DataTable();

            // Create columns from result set
            for (var i = 0; i < reader.FieldCount; i++)
            {
                var columnName = reader.GetName(i);

                if (string.IsNullOrWhiteSpace(columnName))
                    columnName = $"Column{i}";

                var baseName = columnName;
                var suffix = 1;

                // Handle duplicate column names
                while (dataTable.Columns.Contains(columnName))
                {
                    columnName = $"{baseName}_{suffix++}";
                }

                dataTable.Columns.Add(columnName, reader.GetFieldType(i));
            }

            // Read data asynchronously
            while (await reader.ReadAsync(cancellationToken))
            {
                var values = new object[reader.FieldCount];
                reader.GetValues(values);
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        //6. Multiple Result Sets - QueryMultiple
        public async Task<SqlMapper.GridReader> ExecuteStoredProcedureMultipleAsync(string procedureName,object? parameters = null,CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(procedureName);

            var connection = CreateConnection();

            try
            {
                var command = new CommandDefinition(
                    commandText: procedureName,
                    parameters: parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 30,
                    cancellationToken: cancellationToken);

                return await connection.QueryMultipleAsync(command);
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        // First Record
        public async Task<T?> ExecuteStoredProcedureFirstOrDefaultAsync<T>(string procedureName, object? parameters = null, CancellationToken cancellationToken = default)
        {
            using var connection = CreateConnection();

            var command = new CommandDefinition(
                commandText: procedureName,
                parameters: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 30,
                cancellationToken: cancellationToken);

            return await connection.QueryFirstOrDefaultAsync<T>(command);
        }
    }
}
