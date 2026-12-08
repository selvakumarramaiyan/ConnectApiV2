using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Repositories
{
    public class UserClientAssignRepository(ConnectDBContext dbContext, IMapper mapper) : IUserClientAssignRepository
    {
        public async Task<List<UserClientAssignResponseDto>> GetAllAsync( int? userId, int? clientId, bool? active, CancellationToken ct)
        {
            var query = dbContext.UserClientAssigns.AsNoTracking().AsQueryable();

            // UserId takes priority over ClientId
            if (userId.HasValue)
            {
                query = query.Where(x => x.UserId == userId.Value);
            }
            else if (clientId.HasValue)
            {
                var clientIdText = clientId.Value.ToString();

                query = query.Where(x =>
                    x.ClientId != null &&
                    ("," + x.ClientId + ",").Contains("," + clientIdText + ","));
            }


            if (active.HasValue)
                query = query.Where(x => (x.Active ?? false) == active.Value);

            return await query
                .OrderByDescending(x => x.Cid)
                .ProjectTo<UserClientAssignResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(ct);
        }

        public Task<UserClientAssignResponseDto?> GetByIdAsync(int id, CancellationToken ct)
            => dbContext.UserClientAssigns
                .AsNoTracking()
                .Where(x => x.Cid == id)
                .ProjectTo<UserClientAssignResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(ct);

        public Task<UserClientAssign?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken ct)
            => dbContext.UserClientAssigns
                .FirstOrDefaultAsync(x => x.Cid == id && (!activeOnly || x.Active == true), ct);

        public Task<bool> ExistsAsync(int userId, int? excludeId, CancellationToken ct)
         => dbContext.UserClientAssigns.AnyAsync(x =>
             x.UserId == userId &&
             x.Active == true &&
             (excludeId == null || x.Cid != excludeId), ct);

        public async Task AddAsync(UserClientAssign entity, CancellationToken ct)
            => await dbContext.UserClientAssigns.AddAsync(entity, ct);
    }
}
