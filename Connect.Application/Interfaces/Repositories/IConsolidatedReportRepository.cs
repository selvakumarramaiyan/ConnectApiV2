using Connect.Application.DTOs.Requests;
using System.Data.Common;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IConsolidatedReportRepository
    {        
        Task<DbDataReader?> OpenConsolidatedReportAsync(ConsolidatedReportRequestDto request, int loggedInUserId, string loggedInUserRole, CancellationToken cancellationToken);
    }

}
