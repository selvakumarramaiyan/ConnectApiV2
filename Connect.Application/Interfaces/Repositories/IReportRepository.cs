using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using System.Data.Common;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IReportRepository
    {        
        Task<DbDataReader?> OpenConsolidatedReportAsync(ConsolidatedReportRequestDto request, int loggedInUserId, string loggedInUserRole, CancellationToken cancellationToken);
        Task<EOBDailyReportResponseDto> GetEOBDailyReportAsync(EOBDailyReportRequestDto request, int loggedInUserId, CancellationToken cancellationToken);
    }

}
