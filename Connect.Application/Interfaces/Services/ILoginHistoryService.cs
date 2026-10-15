using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface ILoginHistoryService
    {
        Task<ServiceResultInfo<List<LoginHistoryResponseDto>>> GetByUidAsync(int uid, 
            CancellationToken cancellationToken = default);
    }
}
