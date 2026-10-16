using Connect.Domain.Entities;
using System.Data;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetUsersAsync(CancellationToken cancellationToken = default);
        Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(User user, CancellationToken cancellationToken = default);
        Task<DataSet> GetUserTimeSpendAsync(int userId, CancellationToken cancellationToken = default);
        Task<DataTable> GetActiveUsersAsync(CancellationToken cancellationToken = default);
    }
}
