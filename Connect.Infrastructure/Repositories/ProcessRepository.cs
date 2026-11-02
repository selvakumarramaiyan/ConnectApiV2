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
    public sealed class ProcessRepository(ConnectDBContext context, IMapper mapper, ILogger<ProcessRepository> logger) : IProcessRepository
    {
        public async Task AddAsync(ProcessMaster process, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Adding process entity.");

            await context.ProcessMasters.AddAsync(process, cancellationToken);
        }

        public Task<ProcessMaster?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedByIdAsync | Id: {Id}, ActiveOnly: {ActiveOnly}", id, activeOnly);

            return context.ProcessMasters
                .Where(x => x.Id == id)
                .Where(x => !activeOnly || x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> ExistsByNameAsync(string processName, int? excludeId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | ExistsByNameAsync | ProcessName: {ProcessName}, ExcludeId: {ExcludeId}", processName, excludeId);

            return context.ProcessMasters
                .AsNoTracking()
                .AnyAsync(x => x.ProcessName == processName && (excludeId == null || x.Id != excludeId), cancellationToken);
        }

        public Task<ProcessResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Id: {Id}", id);

            return context.ProcessMasters
                .AsNoTracking()
                .Where(x => x.Id == id && x.Active == 1)
                .ProjectTo<ProcessResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<ProcessResponseDto>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | IncludeInactive: {IncludeInactive}", includeInactive);
            return context.ProcessMasters
                .AsNoTracking()
                .Where(x => includeInactive || x.Active == 1)
                .OrderBy(x => x.ProcessName)
                .ThenBy(x => x.Id)
                .ProjectTo<ProcessResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
