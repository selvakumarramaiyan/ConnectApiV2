using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default);
    }
}
