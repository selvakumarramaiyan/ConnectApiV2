using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
namespace Connect.Application.Interfaces.Repositories
{
    public interface IEOBReportRepository
    {
        Task<EOBDailyReportResponseDto> GetEOBDailyReportAsync(EOBDailyReportRequestDto request, int loggedInUserId, CancellationToken cancellationToken);
        Task<EOBMonthlyReportResponseDto?> GetEOBMonthlyReportAsync(EOBMonthlyReportRequestDto request, int loggedInUserId, CancellationToken cancellationToken);
    }
}
