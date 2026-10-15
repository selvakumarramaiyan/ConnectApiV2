using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Repositories
{
    public class ActivityRepository(ConnectDBContext context) : IActivityRepository
    {
        public async Task<ActivityMaster?> GetByIdAsync(int aid, CancellationToken cancellationToken = default)
        {
            return await context.Activities.FirstOrDefaultAsync(x => x.AId == aid, cancellationToken);
        }

        public async Task AddAsync(ActivityMaster activity, CancellationToken cancellationToken = default)
        {
            await context.Activities.AddAsync(activity, cancellationToken);
        }
    }
}
