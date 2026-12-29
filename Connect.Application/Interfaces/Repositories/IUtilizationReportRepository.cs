using Connect.Application.DTOs.Requests;
using System.Data.Common;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IUtilizationReportRepository
    {
        Task<DbDataReader?> OpenUtilizationReportAsync(UtilizationReportRequestDto request,CancellationToken cancellationToken);
    }
}
