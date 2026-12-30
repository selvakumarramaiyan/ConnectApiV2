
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
    public sealed class ClientProfileReportRepository(DapperContext dapperContext, ILogger<ClientProfileReportRepository> logger) : IClientProfileReportRepository
    {
        public async Task<DbDataReader?> OpenClientProfileReportAsync(ClientProfileReportRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | ClientIds: {ClientIds}",
                nameof(OpenClientProfileReportAsync),
                request.ClientIds is { Count: > 0 }
                    ? string.Join(",", request.ClientIds)
                    : "All");

            var connection =
                (SqlConnection)dapperContext.CreateConnection();

            try
            {
                await connection.OpenAsync(cancellationToken);

                var parameters = new DynamicParameters();

                parameters.Add(
                    "@ClientID",
                    ToCsvOrDbNull(request.ClientIds),
                    DbType.String);

                var command = new CommandDefinition(
                    commandText:
                        StoredProcedureNames.Reports.sp_Client_Profile_Report_Dig,
                    parameters: parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 600,
                    cancellationToken: cancellationToken);

                var reader = await connection.ExecuteReaderAsync(
                    command,
                    CommandBehavior.CloseConnection);

                if (!reader.HasRows)
                {
                    logger.LogWarning(
                        "STEP:[2] | {MethodName} | No data found.",
                        nameof(OpenClientProfileReportAsync));

                    await reader.DisposeAsync();

                    return null;
                }

                logger.LogInformation(
                    "STEP:[2] | {MethodName} | Reader opened successfully.",
                    nameof(OpenClientProfileReportAsync));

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
                ? string.Join(",", ids)
                : DBNull.Value;
    }
}
