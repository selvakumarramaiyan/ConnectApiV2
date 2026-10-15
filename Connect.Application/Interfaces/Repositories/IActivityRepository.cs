using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IActivityRepository
    {
        Task<ActivityMaster?> GetByIdAsync(int aid, CancellationToken cancellationToken = default);
        Task AddAsync(ActivityMaster activity, CancellationToken cancellationToken = default);
    }
}
