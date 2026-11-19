using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Infrastructure.Repositories
{
    public sealed class MiscellaneousMasterRepository(ConnectDBContext context, IMapper mapper, ILogger<MiscellaneousMasterRepository> logger) : IMiscellaneousMasterRepository
    {
        public async Task AddAsync(MiscellaneousMaster item, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Adding miscellaneous master entity.");

            await context.MiscellaneousMasters.AddAsync(item, cancellationToken);
        }
        public Task<MiscellaneousMaster?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedByIdAsync | Id: {Id}, ActiveOnly: {ActiveOnly}", id, activeOnly);

            return context.MiscellaneousMasters
                .Where(x => x.MiscellaneousId == id)
                .Where(x => !activeOnly || x.IsActive)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public Task<bool> ExistsByTypeAndCodeAsync(string masterType, string masterCode, int? excludeId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | ExistsByTypeAndCodeAsync | MasterType: {MasterType}, MasterCode: {MasterCode}, ExcludeId: {ExcludeId}",
                masterType, masterCode, excludeId);

            return context.MiscellaneousMasters
                .AsNoTracking()
                .AnyAsync(x => x.MasterType == masterType && x.MasterCode == masterCode
                               && (excludeId == null || x.MiscellaneousId != excludeId), cancellationToken);
        }
        public Task<MiscellaneousMasterResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Id: {Id}", id);

            return context.MiscellaneousMasters
                .AsNoTracking()
                .Where(x => x.MiscellaneousId == id && x.IsActive)
                .ProjectTo<MiscellaneousMasterResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public Task<List<MiscellaneousMasterResponseDto>> GetAllAsync(string? masterType, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | MasterType: {MasterType}, IncludeInactive: {IncludeInactive}", masterType, includeInactive);

            return context.MiscellaneousMasters
                .AsNoTracking()
                .Where(x => masterType == null || x.MasterType == masterType)
                .Where(x => includeInactive || x.IsActive)
                .OrderBy(x => x.MasterType)
                .ThenBy(x => x.DisplayOrder)
                .ThenBy(x => x.MasterName)
                .ThenBy(x => x.MiscellaneousId)
                .ProjectTo<MiscellaneousMasterResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
