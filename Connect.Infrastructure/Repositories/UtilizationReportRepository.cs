using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Repositories;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Data.Common;
namespace Connect.Infrastructure.Repositories
{
    public sealed class UtilizationReportRepository(DapperContext dapperContext,ILogger<UtilizationReportRepository> logger): IUtilizationReportRepository
    {
        public async Task<DbDataReader?> OpenUtilizationReportAsync( UtilizationReportRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | FromDate: {FromDate}, ToDate: {ToDate}",
                nameof(OpenUtilizationReportAsync),
                request.FromDate,
                request.ToDate);

            var connection = (SqlConnection)dapperContext.CreateConnection();

            try
            {
                await connection.OpenAsync(cancellationToken);

                var parameters = new DynamicParameters();

                parameters.Add(
                    "@FromDate",
                    request.FromDate!.Value.Date,
                    DbType.Date);

                parameters.Add(
                    "@ToDate",
                    request.ToDate!.Value.Date,
                    DbType.Date);

                parameters.Add(
                    "@ProcessorID",
                    ToCsvOrDbNull(request.ProcessorIds),
                    DbType.String);

                var command = new CommandDefinition(
                    commandText: StoredProcedureNames.Reports.sp_Utilization_Report_Dig,
                    parameters: parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 600,
                    cancellationToken: cancellationToken);

                // CloseConnection ensures the connection is closed
                // when the returned reader is disposed.
                var reader = await connection.ExecuteReaderAsync(
                    command,
                    CommandBehavior.CloseConnection);
                if (!reader.HasRows)
                {
                    logger.LogWarning(
                        "STEP:[2] | {MethodName} | No data found.",
                        nameof(OpenUtilizationReportAsync));

                    await reader.DisposeAsync();

                    return null;
                }


                logger.LogInformation(
                    "STEP:[2] | {MethodName} | Reader opened.",
                    nameof(OpenUtilizationReportAsync));

                return reader;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }

        private static object ToCsvOrDbNull(List<int>? ids) =>
            ids is { Count: > 0 }
                ? string.Join(',', ids)
                : DBNull.Value;
    }
}
