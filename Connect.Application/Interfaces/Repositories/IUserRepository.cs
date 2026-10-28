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
    }
}
