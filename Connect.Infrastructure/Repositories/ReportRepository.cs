using AutoMapper;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Repositories;
using Connect.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Data.Common;

namespace Connect.Infrastructure.Repositories
{

    public sealed class ReportRepository(ConnectDBContext context, ILogger<ReportRepository> logger) : IReportRepository
    {
        public async Task<DbDataReader?> OpenConsolidatedReportAsync(ConsolidatedReportRequestDto request, int loggedInUserId, int loggedInUserRole, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | {MethodName} | FromDate: {FromDate}, ToDate: {ToDate}",
                nameof(OpenConsolidatedReportAsync), request.FromDate, request.ToDate);

            var connection = new SqlConnection(context.Database.GetConnectionString());
            var command = new SqlCommand("SP_Consolidated_Report", connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 600
            };

            command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = request.FromDate!.Value;
            command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = request.ToDate!.Value;
            command.Parameters.Add("@ClientID", SqlDbType.VarChar).Value = string.Join(',', request.ClientIds);
            command.Parameters.Add("@ProcessID", SqlDbType.VarChar).Value = string.Join(',', request.ProcessIds);
            command.Parameters.Add("@SubProcessID", SqlDbType.VarChar).Value = ToCsvOrDbNull(request.SubProcessIds);
            command.Parameters.Add("@ProcessorID", SqlDbType.VarChar).Value = ToCsvOrDbNull(request.ProcessorIds);
            command.Parameters.Add("@QCBy", SqlDbType.VarChar).Value = ToCsvOrDbNull(request.QcByIds);
            command.Parameters.Add("@LoggedInUserID", SqlDbType.Int).Value = loggedInUserId;
            command.Parameters.Add("@LoggedInUserRole", SqlDbType.Int).Value = loggedInUserRole;

            SqlDataReader? reader = null;
            try
            {
                await connection.OpenAsync(cancellationToken);
                reader = await command.ExecuteReaderAsync(
                    CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection, cancellationToken);

                if (!await reader.ReadAsync(cancellationToken))
                {
                    logger.LogWarning("STEP:[1] | {MethodName} | No data found.", nameof(OpenConsolidatedReportAsync));
                    await reader.DisposeAsync();   // also closes the connection
                    return null;
                }

                logger.LogInformation("STEP:[2] | {MethodName} | Reader opened.", nameof(OpenConsolidatedReportAsync));
                return reader;
            }
            catch
            {
                if (reader is not null) await reader.DisposeAsync();
                await connection.DisposeAsync();
                throw;
            }
        }

        private static object ToCsvOrDbNull(List<int>? ids) =>
            ids is { Count: > 0 } ? string.Join(',', ids) : DBNull.Value;
    }
}
