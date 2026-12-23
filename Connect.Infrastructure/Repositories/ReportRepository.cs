using AutoMapper;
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

    public sealed class ReportRepository(DapperContext dapperContext, ILogger<ReportRepository> logger) : IReportRepository
    {
        public async Task<DbDataReader?> OpenConsolidatedReportAsync( ConsolidatedReportRequestDto request, int loggedInUserId, string loggedInUserRole,CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | FromDate: {FromDate}, ToDate: {ToDate}",
                nameof(OpenConsolidatedReportAsync),
                request.FromDate,
                request.ToDate);

            var connection = (SqlConnection)dapperContext.CreateConnection();

            try
            {
                await connection.OpenAsync(cancellationToken);

                var parameters = new DynamicParameters();

                parameters.Add("@FromDate", request.FromDate!.Value, DbType.DateTime);
                parameters.Add("@ToDate", request.ToDate!.Value, DbType.DateTime);
                parameters.Add("@ClientID", ToCsvOrDbNull(request.ClientIds), DbType.String);
                parameters.Add("@ProcessID", ToCsvOrDbNull(request.ProcessIds), DbType.String);
                parameters.Add("@SubProcessID", ToCsvOrDbNull(request.SubProcessIds), DbType.String);
                parameters.Add("@ProcessorID", ToCsvOrDbNull(request.ProcessorIds), DbType.String);
                parameters.Add("@QCBy", ToCsvOrDbNull(request.QcByIds), DbType.String);
                parameters.Add("@LoggedInUserID", loggedInUserId, DbType.Int32);
                parameters.Add("@LoggedInUserRole", loggedInUserRole, DbType.String);

                var command = new CommandDefinition(
                    commandText: StoredProcedureNames.Reports.sp_Consolidated_Report_Dig,
                    parameters: parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 600,
                    cancellationToken: cancellationToken);

                var reader = await connection.ExecuteReaderAsync(command);

                if (!await reader.ReadAsync(cancellationToken))
                {
                    logger.LogWarning(
                        "STEP:[1] | {MethodName} | No data found.",
                        nameof(OpenConsolidatedReportAsync));

                    await reader.DisposeAsync();
                    await connection.DisposeAsync();

                    return null;
                }

                logger.LogInformation(
                    "STEP:[2] | {MethodName} | Reader opened.",
                    nameof(OpenConsolidatedReportAsync));

                return reader;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }
        public async Task<DbDataReader?> OpenSpliConsolidatedReportAsync(ConsolidatedSpliReportRequestDto request,CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} |  FromDate: {FromDate}, ToDate: {ToDate}",
                nameof(OpenSpliConsolidatedReportAsync),               
                request.FromDate,
                request.ToDate);

            var connection = (SqlConnection)dapperContext.CreateConnection();

            try
            {
                await connection.OpenAsync(cancellationToken);

                var parameters = new DynamicParameters();

                parameters.Add(
                    "@FromDate",
                    request.FromDate!.Value,
                    DbType.DateTime);

                parameters.Add(
                    "@ToDate",
                    request.ToDate!.Value,
                    DbType.DateTime);

                // SPLI Client ID
                parameters.Add(
                    "@ClientID",
                    "6",
                    DbType.String,
                    size: -1);

                //------------------------------------------------------------------
                // 3. EXECUTE STORED PROCEDURE
                //------------------------------------------------------------------

                var command = new CommandDefinition(
                    commandText: StoredProcedureNames.Reports
                        .SP_Consolidated_Report_In_SPLI,
                    parameters: parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 600,
                    cancellationToken: cancellationToken);

                var reader = await connection.ExecuteReaderAsync(command);

                //------------------------------------------------------------------
                // 4. CHECK DATA AVAILABILITY
                //------------------------------------------------------------------

                if (!await reader.ReadAsync(cancellationToken))
                {
                    logger.LogWarning(
                        "STEP:[3] | {MethodName} | No data found.",
                        nameof(OpenSpliConsolidatedReportAsync));

                    await reader.DisposeAsync();
                    await connection.DisposeAsync();

                    return null;
                }

                logger.LogInformation(
                    "STEP:[4] | {MethodName} | Reader opened successfully.",
                    nameof(OpenSpliConsolidatedReportAsync));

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
