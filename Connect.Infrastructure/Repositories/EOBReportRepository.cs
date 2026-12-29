using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Microsoft.Extensions.Logging;

namespace Connect.Infrastructure.Repositories
{
    public class EOBReportRepository(DapperContext dapperContext, ILogger<EOBReportRepository> logger) : IEOBReportRepository
    {
        public async Task<EOBDailyReportResponseDto> GetEOBDailyReportAsync( EOBDailyReportRequestDto request,int loggedInUserId,CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | UserID: {UserID}, ProcessDate: {ProcessDate}, ProcessorID: {ProcessorID}, ClientIDs: {ClientIDs}",
                nameof(GetEOBDailyReportAsync),
                loggedInUserId,
                request.ProcessDate.Date,
                request.ProcessorID,
                ToCsvOrDbNull(request.ClientIDs));

            var parameters = new
            {
                UserID = loggedInUserId,
                ClientIDs = ToCsvOrDbNull(request.ClientIDs),
                ProcessorID = request.ProcessorID,
                ProcessDate = request.ProcessDate.Date
            };

            using var result =
                await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.Reports.sp_GetEOBDailyReport_Dig,
                    parameters,
                    cancellationToken);

            var response = new EOBDailyReportResponseDto
            {
                ProductionDetails =
                    (await result.ReadAsync<EOBProductionDetailsDto>()).ToList(),

                ProductionSummary =
                    (await result.ReadAsync<EOBProductionSummaryDto>()).ToList(),

                QCAuditDetails =
                    (await result.ReadAsync<EOBAuditDetailsDto>()).ToList(),

                QCAuditSummary =
                    (await result.ReadAsync<EOBAuditSummaryDto>()).ToList(),

                ClientWiseTotalTime =
                    (await result.ReadAsync<EOBClientWiseTotalTimeDto>()).ToList(),

                ProcessWiseCount =
                    (await result.ReadAsync<EOBProcessWiseCountDto>()).ToList(),

                OverallSummary =
                    await result.ReadFirstOrDefaultAsync<EOBOverallSummaryDto>()
            };

            return response;
        }
        public async Task<EOBMonthlyReportResponseDto?> GetEOBMonthlyReportAsync(EOBMonthlyReportRequestDto request, int loggedInUserId, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | UserID: {UserID}, Month: {Month}, Year: {Year}, ProcessorID: {ProcessorID}, ClientIDs: {ClientIDs}",
                nameof(GetEOBMonthlyReportAsync),
                loggedInUserId,
                request.Month,
                request.Year,
                request.ProcessorID,
                ToCsvOrDbNull(request.ClientIDs));

            var parameters = new
            {
                UserID = loggedInUserId,
                ClientIDs = ToCsvOrDbNull(request.ClientIDs),
                ProcessorID = request.ProcessorID,
                Month = request.Month,
                Year = request.Year
            };

            using var result =
                await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.Reports.sp_GetEOBMonthlyReport_Dig,
                    parameters,
                    cancellationToken);

            var response = new EOBMonthlyReportResponseDto
            {
                // Result Set 1: Report Header
                ReportHeader =
                    await result.ReadFirstOrDefaultAsync<EOBMonthlyReportHeaderDto>()
            };

            if (response.ReportHeader is null)
            {
                return null;
            }

            // Result Set 2: Production Details
            response.ProductionDetails =
                (await result.ReadAsync<EOBMonthlyProductionDetailsDto>())
                .ToList();

            // Result Set 3: Audit Details
            response.QCAuditDetails =
                (await result.ReadAsync<EOBMonthlyProductionDetailsDto>())
                .ToList();

            // Result Set 4: Process-wise Count
            response.ProcessWiseCount =
                (await result.ReadAsync<EOBMonthlyProcessWiseCountDto>())
                .ToList();

            // Result Set 5: Client-wise Total Time
            response.ClientWiseTotalTime =
                (await result.ReadAsync<EOBMonthlyClientWiseTotalTimeDto>())
                .ToList();

            // Result Set 6: Overall Summary
            response.OverallSummary =
                await result.ReadFirstOrDefaultAsync<EOBMonthlyOverallSummaryDto>();

            return response;
        }

        private static object ToCsvOrDbNull(List<int>? ids) =>
            ids is { Count: > 0 }
                ? string.Join(',', ids)
                : DBNull.Value;
    }
}
