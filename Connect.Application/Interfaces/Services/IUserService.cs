using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Microsoft.AspNetCore.Http;

namespace Connect.Application.Interfaces.Services
{
    public interface IUserService
    {    
        Task<ServiceResultInfo<UserResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<UserTimeSpendDetailsResponseDto>> GetUserTimeSpendAsync(int userId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ActiveUserResponseDto>>> GetActiveUsersAsync(CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<UserSavedDto>> CreateUserAsync(  CreateUserRequestDto request, IFormFile? photo, int actorUserId, CancellationToken ct);
        Task<ServiceResultInfo<UserSavedDto>> UpdateUserAsync(int userId, UpdateUserRequestDto request, IFormFile? photo, int actorUserId, CancellationToken ct);

        Task<ServiceResultInfo<bool>> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);

        Task<int> AssignClientAsync(int userId, UserClientAssignRequestDto request, int actorUserId, CancellationToken cancellationToken = default);

        Task<int> UpdateClientAsync(int userId, UserClientUpdateRequestDto request, int actorUserId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<bool>> AssignAsync(AssignProcessRequestDto request, int createdBy);

        Task<ServiceResultInfo<bool>> UpdateAsync(UpdateProcessRequestDto request, int updatedBy);

        Task<ServiceResultInfo<PagedResponseDto<UserResponseDto>>> GetAllAsync(int page = 1, int pageSize = 10, string? search = null, string? sortBy = null, string? sortDirection = "asc", CancellationToken cancellationToken = default);
    }
}
