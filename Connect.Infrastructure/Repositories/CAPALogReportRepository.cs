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
    public sealed class CAPALogReportRepository(DapperContext dapperContext, ILogger<CAPALogReportRepository> logger) : ICAPALogReportRepository
    {
        public async Task<DbDataReader?> OpenCAPALogReportAsync(CAPALogReportRequestDto request,CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | ClientIds: {ClientIds} | FromDate: {FromDate} | ToDate: {ToDate}",
                nameof(OpenCAPALogReportAsync),
                string.Join(",", request.ClientIds),
                request.FromDate,
                request.ToDate);

            var connection =
                (SqlConnection)dapperContext.CreateConnection();

            try
            {
                await connection.OpenAsync(cancellationToken);

                var parameters = new DynamicParameters();

                parameters.Add(
                    "@LoggedInUserId",
                    request.LoggedInUserId,
                    DbType.Int32);

                parameters.Add(
                    "@RoleId",
                    request.RoleId,
                    DbType.String,
                    size: 10);

                parameters.Add(
                    "@FromDate",
                    request.FromDate!.Value.Date,
                    DbType.Date);

                parameters.Add(
                    "@ToDate",
                    request.ToDate!.Value.Date,
                    DbType.Date);

                parameters.Add(
                    "@ClientIds",
                    string.Join(",", request.ClientIds),
                    DbType.String);

                parameters.Add(
                    "@ProcessorIds",
                    ToCsvOrDbNull(request.ProcessorIds),
                    DbType.String);

                parameters.Add(
                    "@IssueTypes",
                    ToCsvOrDbNull(request.IssueTypes),
                    DbType.String);

                parameters.Add(
                    "@Statuses",
                    ToCsvOrDbNull(request.Statuses),
                    DbType.String);

                var command = new CommandDefinition(
                    commandText: StoredProcedureNames.Reports.sp_CAPALog_Report_Dig,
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
                        "STEP:[2] | {MethodName} | No CAPA records found.",
                        nameof(OpenCAPALogReportAsync));

                    await reader.DisposeAsync();

                    return null;
                }

                logger.LogInformation(
                    "STEP:[2] | {MethodName} | Reader opened successfully.",
                    nameof(OpenCAPALogReportAsync));

                return reader;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }

        private static object ToCsvOrDbNull<T>(List<T>? values)
        {
            return values is { Count: > 0 }
                ? string.Join(",", values)
                : DBNull.Value;
        }
    }
}
