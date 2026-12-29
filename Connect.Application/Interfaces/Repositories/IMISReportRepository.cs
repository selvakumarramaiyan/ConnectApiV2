using Connect.Application.DTOs.Requests;
using System.Data.Common;

namespace Connect.Application.Interfaces.Repositories
{

    public interface IMISReportRepository
    {
        Task<DbDataReader?> OpenMISReportAsync( MISReportRequestDto request, CancellationToken cancellationToken);
    }

}
