using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Repositories
{
    public interface ILoginHistoryRepository
    {
        Task<List<LoginHistoryResponseDto>> GetByUidAsync(int uid, CancellationToken cancellationToken = default);
    }
}
