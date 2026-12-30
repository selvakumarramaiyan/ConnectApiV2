using Connect.Application.DTOs.Requests;
using System.Data.Common;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientProfileReportRepository
    {
        Task<DbDataReader?> OpenClientProfileReportAsync(ClientProfileReportRequestDto request,CancellationToken cancellationToken);
    }

}
