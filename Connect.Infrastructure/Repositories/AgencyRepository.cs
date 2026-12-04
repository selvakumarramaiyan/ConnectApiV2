using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Connect.Infrastructure.Repositories
{
    public class AgencyRepository(ConnectDBContext context, ILogger<AgencyRepository> logger) : IAgencyRepository
    {

        public async Task<(List<AgencyResponseDto> Items, int TotalCount)> GetGridAsync(int page, int pageSize,
            string? search, string? sortBy, string? sortDirection, bool? active,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetGridAsync | Page: {Page}, PageSize: {PageSize}, Search: {Search}, Active: {Active}",
                page, pageSize, search, active);

            var query = context.Agencies.AsNoTracking().AsQueryable();

            if (active.HasValue)
                query = query.Where(x => x.Active == (active.Value ? 1 : 0));

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim();
                query = query.Where(x => x.AgencyName != null && x.AgencyName.Contains(keyword));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var descending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);

            query = sortBy?.Trim().ToLowerInvariant() switch
            {
                "agencyid" => descending ? query.OrderByDescending(x => x.AgencyID) : query.OrderBy(x => x.AgencyID),
                "active" => descending ? query.OrderByDescending(x => x.Active).ThenBy(x => x.AgencyID)
                    : query.OrderBy(x => x.Active).ThenBy(x => x.AgencyID),
                _ => descending ? query.OrderByDescending(x => x.AgencyName).ThenBy(x => x.AgencyID)
                    : query.OrderBy(x => x.AgencyName).ThenBy(x => x.AgencyID)
            };

            var agencies = await query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(x => new AgencyResponseDto
                {
                    AgencyID = x.AgencyID,
                    AgencyName = x.AgencyName ?? string.Empty,
                    Active = x.Active ?? 0
                }).ToListAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetGridAsync | ReturnedCount: {ReturnedCount}, TotalCount: {TotalCount}",
                agencies.Count, totalCount);

            return (agencies, totalCount);
        }


        public async Task<AgencyResponseDto?> GetByIdAsync(int agencyId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | AgencyId: {AgencyId}", agencyId);
            var agency = await context.Agencies.AsNoTracking().Where(x => x.AgencyID == agencyId).Select(x => new AgencyResponseDto
            {
                AgencyID = x.AgencyID,
                AgencyName = x.AgencyName ?? string.Empty,
                Active = x.Active ?? 0
            }).FirstOrDefaultAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetByIdAsync | Found: {Found}", agency is not null);
            return agency;
        }

        public async Task<bool> ExistsByNameAsync(string agencyName, int? excludeAgencyId = null, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | ExistsByNameAsync | Checking duplicate agency name");
            return await context.Agencies.AsNoTracking().AnyAsync(x =>
                x.Active == 1 && x.AgencyName == agencyName &&
                (!excludeAgencyId.HasValue || x.AgencyID != excludeAgencyId.Value), cancellationToken);
        }

        public async Task<AgencyResponseDto> AddAsync(string agencyName, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Creating agency");
            var agency = new Agency { AgencyName = agencyName, Active = 1 };
            await context.Agencies.AddAsync(agency, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation("STEP:[2] | AddAsync | Created AgencyId: {AgencyId}", agency.AgencyID);
            return new AgencyResponseDto { AgencyID = agency.AgencyID, AgencyName = agency.AgencyName, Active = 1 };
        }

        public async Task<AgencyResponseDto?> UpdateAsync(int agencyId, string agencyName, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | UpdateAsync | AgencyId: {AgencyId}", agencyId);
            var agency = await context.Agencies.FirstOrDefaultAsync(x => x.AgencyID == agencyId && x.Active == 1, cancellationToken);
            if (agency is null) return null;

            agency.AgencyName = agencyName;
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | UpdateAsync | Updated AgencyId: {AgencyId}", agencyId);
            return new AgencyResponseDto { AgencyID = agency.AgencyID, AgencyName = agency.AgencyName, Active = agency.Active ?? 0 };
        }

        public async Task<bool> DeleteAsync(int agencyId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteAsync | AgencyId: {AgencyId}", agencyId);
            var agency = await context.Agencies.FirstOrDefaultAsync(x => x.AgencyID == agencyId, cancellationToken);
            if (agency is null) return false;

            if (agency.Active != 0)
            {
                agency.Active = 0;
                await context.SaveChangesAsync(cancellationToken);
            }

            logger.LogInformation("STEP:[2] | DeleteAsync | Deactivated AgencyId: {AgencyId}", agencyId);
            return true;
        }
    }
}
