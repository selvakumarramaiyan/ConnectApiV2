using Connect.Application.Interfaces;
using Connect.Infrastructure.Data;

namespace Connect.Infrastructure
{
    public sealed class UnitOfWork(ConnectDBContext context) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return context.SaveChangesAsync(cancellationToken);
        }
    }
}
