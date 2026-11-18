using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Connect.Infrastructure.Repositories
{
    public sealed class RoleTypeRepository(ConnectDBContext context, IMapper mapper, ILogger<RoleTypeRepository> logger) : IRoleTypeRepository
    {
        public async Task AddAsync(RoleType role, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Adding role type entity.");

            await context.RoleTypes.AddAsync(role, cancellationToken);
        }

        public Task<RoleType?> GetTrackedByIdAsync(int roleId, bool activeOnly, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedByIdAsync | RoleId: {RoleId}, ActiveOnly: {ActiveOnly}", roleId, activeOnly);

            return context.RoleTypes
                .Where(x => x.RoleId == roleId)
                .Where(x => !activeOnly || x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> ExistsByNameAsync(string roleName, int? excludeId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | ExistsByNameAsync | RoleName: {RoleName}, ExcludeId: {ExcludeId}", roleName, excludeId);

            return context.RoleTypes
                .AsNoTracking()
                .AnyAsync(x => x.RoleName == roleName && (excludeId == null || x.RoleId != excludeId), cancellationToken);
        }

        public Task<RoleTypeResponseDto?> GetByIdAsync(int roleId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | RoleId: {RoleId}", roleId);

            return context.RoleTypes
                .AsNoTracking()
                .Where(x => x.RoleId == roleId && x.Active == 1)
                .ProjectTo<RoleTypeResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<RoleTypeResponseDto>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | IncludeInactive: {IncludeInactive}", includeInactive);

            return context.RoleTypes
                .AsNoTracking()
                .Where(x => includeInactive || x.Active == 1)
                .OrderBy(x => x.RoleName)
                .ThenBy(x => x.RoleId)
                .ProjectTo<RoleTypeResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
