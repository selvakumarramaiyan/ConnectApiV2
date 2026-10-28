using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<ServiceResultInfo<IEnumerable<UserResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<UserResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<UserTimeSpendDetailsResponseDto>> GetUserTimeSpendAsync(int userId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ActiveUserResponseDto>>> GetActiveUsersAsync(CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<UserSavedDto>> CreateUserAsync(CreateUserRequestDto request, string? photoPath, int actorUserId, CancellationToken ct);
        Task<ServiceResultInfo<UserSavedDto>> UpdateUserAsync(int userId, UpdateUserRequestDto request, string? photoPath, int actorUserId, CancellationToken ct);

        Task<ServiceResultInfo<object>> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);

        Task<int> AssignClientAsync(int userId, UserClientAssignRequestDto request, int actorUserId, CancellationToken cancellationToken = default);

        Task<int> UpdateClientAsync(int userId, UserClientUpdateRequestDto request, int actorUserId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<object>> AssignAsync(AssignProcessRequestDto request, int createdBy);

        Task<ServiceResultInfo<object>> UpdateAsync(UpdateProcessRequestDto request, int updatedBy);
    }
}
