using Connect.Application.DTOs.Requests;
using Connect.Domain.Entities;
using System.Data;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<USERS_MASTERS>> GetUsersAsync(CancellationToken cancellationToken = default);
        Task<USERS_MASTERS?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(USERS_MASTERS user, CancellationToken cancellationToken = default);
        Task<DataSet> GetUserTimeSpendAsync(int userId, CancellationToken cancellationToken = default);
        Task<DataTable> GetActiveUsersAsync(CancellationToken cancellationToken = default);

        Task<USERS_MASTERS?> GetUserByValueAsync(string UserInput, CancellationToken cancellationToken = default);


        // New EF Core methods
        Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);

        Task<bool> EmailExistsAsync( string email,int? excludeUserId = null, CancellationToken cancellationToken = default);

        Task SaveUserWithReportingManagerAsync(USERS_MASTERS user,int reportingManagerId,bool isNew, CancellationToken cancellationToken = default);

        Task<bool> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);

        Task<int> AssignClientAsync(
               int userId,
               UserClientAssignRequestDto request,
               int createdBy,
               CancellationToken cancellationToken = default);

        Task<int> UpdateClientAsync(
            int userId,
            UserClientUpdateRequestDto request,
            int updatedBy,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(string userId, int clientId);
        Task AddAsync(UserProcessAssignment entity);
        void Update(UserProcessAssignment entity);
        Task<UserProcessAssignment?> GetActiveAsync(string userId, int clientId);


    }
}
