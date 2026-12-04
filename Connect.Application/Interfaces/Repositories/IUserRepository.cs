using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System.Data;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<DataSet> GetUserTimeSpendAsync(int userId, CancellationToken cancellationToken = default);
        // New EF Core methods
        Task<PagedResponseDto<UserResponseDto>> GetGridAsync(int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? Active = true, CancellationToken cancellationToken = default);
        Task<USERS_MASTERS?> GetUserByValueAsync(string UserInput, CancellationToken cancellationToken = default);
        Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);
        Task<USERS_MASTERS?> GetUserByIdAsync(int userId, CancellationToken ct);
        Task<bool> EmailExistsAsync(string email, int? excludeUserId = null, CancellationToken cancellationToken = default);
        Task SaveUserWithReportingManagerAsync(USERS_MASTERS user, int reportingManagerId, bool isNew, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);
        Task<int> AssignClientAsync(int userId, UserClientAssignRequestDto request, int createdBy, CancellationToken cancellationToken = default);
        Task<int> UpdateClientAsync(int userId, UserClientUpdateRequestDto request, int updatedBy, CancellationToken cancellationToken = default);
        Task<bool> UserProcessExistsAsync(string userId, int clientId);
        Task UserProcessAddAsync(UserProcessAssignment entity);
        void UserProcessUpdate(UserProcessAssignment entity);
        Task<UserProcessAssignment?> GetActiveAsync(string userId, int clientId);
        Task<bool> UserActivationAsync(int userId, string emailAddress, CancellationToken cancellationToken = default);
        Task<List<UserLookupDto>> GetManagersAsync(CancellationToken cancellationToken = default);
        Task<List<UserLookupDto>?> GetClientManagersAsync(int ClientId, CancellationToken cancellationToken = default);
        Task<List<UserDropdownResponseDto>> GetAllAsync( CancellationToken cancellationToken = default);
    }
}
