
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
    public sealed class MISReportRepository(DapperContext dapperContext,ILogger<MISReportRepository> logger): IMISReportRepository
    {
        public async Task<DbDataReader?> OpenMISReportAsync( MISReportRequestDto request,CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | Action: {Action}, Month: {Month}, Year: {Year}",
                nameof(OpenMISReportAsync),
                request.Action,
                request.Month,
                request.Year);

            var connection =
                (SqlConnection)dapperContext.CreateConnection();

            try
            {
                await connection.OpenAsync(cancellationToken);

                var parameters = new DynamicParameters();

                parameters.Add(
                    "@Action",
                    request.Action,
                    DbType.Int32);

                parameters.Add(
                    "@Month",
                    request.Month,
                    DbType.Int32);

                parameters.Add(
                    "@Year",
                    request.Year,
                    DbType.Int32);

                parameters.Add(
                    "@ClientID",
                    ToCsvOrDbNull(request.ClientIds),
                    DbType.String);

                parameters.Add(
                    "@ProcessID",
                    ToCsvOrDbNull(request.ProcessIds),
                    DbType.String);

                var command = new CommandDefinition(
                    commandText:
                        StoredProcedureNames.Reports.sp_MIS_Report_Dig,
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
                        nameof(OpenMISReportAsync));

                    await reader.DisposeAsync();

                    return null;
                }

                logger.LogInformation(
                    "STEP:[2] | {MethodName} | Reader opened successfully.",
                    nameof(OpenMISReportAsync));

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
