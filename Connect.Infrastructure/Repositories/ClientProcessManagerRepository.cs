using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Repositories
{
    public class ClientProcessManagerRepository(ConnectDBContext dbContext, IMapper mapper): IClientProcessManagerRepository
    {
        public async Task<List<ClientProcessManagerResponseDto>> GetAllAsync(int? clientId, int? processId, int? managerUserId, int? userId, bool? active, CancellationToken ct)
        {
            var query = dbContext.ClientProcessManagers.AsNoTracking().AsQueryable();

            if (clientId.HasValue) query = query.Where(x => x.ClientId == clientId);
            if (processId.HasValue) query = query.Where(x => x.ProcessId == processId);
            if (managerUserId.HasValue) query = query.Where(x => x.ManagerUserId == managerUserId);
            if (userId.HasValue) query = query.Where(x => x.UserId == userId);
            if (active.HasValue) query = query.Where(x => x.Active == (active.Value ? 1 : 0));

            return await query
                .OrderByDescending(x => x.Id)
                .ProjectTo<ClientProcessManagerResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(ct);
        }
        public Task<ClientProcessManagerResponseDto?> GetByIdAsync(int id, CancellationToken ct)
            => dbContext.ClientProcessManagers
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ProjectTo<ClientProcessManagerResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(ct);
        public Task<ClientProcessManager?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken ct)
            => dbContext.ClientProcessManagers
                .FirstOrDefaultAsync(x => x.Id == id && (!activeOnly || x.Active == 1), ct);
        public Task<bool> ExistsAsync(int clientId, int processId, int managerUserId, int userId, int? excludeId, CancellationToken ct)
            => dbContext.ClientProcessManagers.AnyAsync(x =>
                x.ClientId == clientId &&
                x.ProcessId == processId &&
                x.ManagerUserId == managerUserId &&
                x.UserId == userId &&
                x.Active == 1 &&
                (excludeId == null || x.Id != excludeId), ct);
        public async Task AddAsync(ClientProcessManager entity, CancellationToken ct)
            => await dbContext.ClientProcessManagers.AddAsync(entity, ct);
    }
}
