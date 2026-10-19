using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<ServiceResultInfo<IEnumerable<UserResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<UserResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<int>> SaveAsync(UserSaveRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<UserTimeSpendDetailsResponseDto>> GetUserTimeSpendAsync(int userId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ActiveUserResponseDto>>> GetActiveUsersAsync(CancellationToken cancellationToken = default);
    }
}
