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
        Task<ServiceResultInfo<UserSavedDto>> SaveUserAsync(int userId, UserSaveRequestDtoBase request, IFormFile? photo, int actorUserId, CancellationToken ct);
        Task<ServiceResultInfo<bool>> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);
        Task<int> AssignClientAsync(int userId, UserClientAssignRequestDto request, int actorUserId, CancellationToken cancellationToken = default);
        Task<int> UpdateClientAsync(int userId, UserClientUpdateRequestDto request, int actorUserId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> AssignAsync(AssignProcessRequestDto request, int createdBy);
        Task<ServiceResultInfo<bool>> UpdateAsync(UpdateProcessRequestDto request, int updatedBy);
        Task<ServiceResultInfo<PagedResponseDto<UserResponseDto>>> GetGridAsync(int page = 1, int pageSize = 10, string? search = null, string? sortBy = null, string? sortDirection = "asc",bool? Active=true, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<UserLookupDto>>> GetManagersAsync(CancellationToken cancellationToken = default);
        Task<UserPhotoDto?> GetUserPhotoAsync(int userId, CancellationToken ct);
        Task<ServiceResultInfo<List<UserLookupDto>>> GetUserLookupAsync(CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<UserDropdownResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    }
}
