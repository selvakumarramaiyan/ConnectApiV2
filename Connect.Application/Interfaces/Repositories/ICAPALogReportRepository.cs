using Connect.Application.DTOs.Requests;
using System.Data.Common;

namespace Connect.Application.Interfaces.Repositories
{
    public interface ICAPALogReportRepository
    {
        Task<DbDataReader?> OpenCAPALogReportAsync(CAPALogReportRequestDto request, CancellationToken cancellationToken);
    }
}
