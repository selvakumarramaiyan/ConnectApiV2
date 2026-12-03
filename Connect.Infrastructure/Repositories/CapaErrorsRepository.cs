using AutoMapper;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Connect.Infrastructure.Repositories
{
    public class CapaErrorsRepository(ConnectDBContext context, ILogger<CapaErrorsRepository> logger) : ICapaErrorsRepository
    {
        public async Task<List<CAPAErrorMaster>> GetCapaErrorAllAsync(string type, int? errorId, CancellationToken ct)
        {
            logger.LogInformation(
                "STEP:[1] | GetCapaErrorAllAsync | Type: {Type}, ErrorId: {ErrorId}",
                type, errorId);

            var query = context.Set<CAPAErrorMaster>()
                .AsNoTracking();

            if (type.Equals("Error", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.ParentErrorId == null);
            }
            else if (type.Equals("SubError", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.ParentErrorId == errorId);
            }

            return await query
                .OrderBy(x => x.ParentErrorId)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.ErrorName)
                .ToListAsync(ct);
        }
        public async Task<CAPAErrorMaster?> GetCapaErrorByIdAsync(int id, CancellationToken ct)
        {
            logger.LogInformation("STEP:[1] | GetCapaErrorByIdAsync | ErrorId: {ErrorId}", id);

            return await context.Set<CAPAErrorMaster>()
                .AsNoTracking()
                .Include(x => x.ParentError)
                .FirstOrDefaultAsync(x => x.ErrorId == id, ct);
        }
        public async Task<CAPAErrorMaster?> GetCapaErrorTrackedByIdAsync(int id, CancellationToken ct)
        {
            logger.LogInformation("STEP:[1] | GetCapaErrorTrackedByIdAsync | ErrorId: {ErrorId}", id);

            return await context.Set<CAPAErrorMaster>()
                .FirstOrDefaultAsync(x => x.ErrorId == id, ct);
        }
        public async Task AddCapaErrorAsync(CAPAErrorMaster entity, CancellationToken ct)
        {
            logger.LogInformation("STEP:[1] | AddCapaErrorAsync | Adding CAPA error master entity.");

            await context.Set<CAPAErrorMaster>().AddAsync(entity, ct);
        }
        public async Task<bool> ExistsAsync(string errorName, int? parentErrorId, int excludeId, CancellationToken ct)
        {
            logger.LogInformation(
                "STEP:[1] | ExistsAsync | ErrorName: {ErrorName}, ParentErrorId: {ParentErrorId}, ExcludeId: {ExcludeId}",
                errorName, parentErrorId, excludeId);

            return await context.Set<CAPAErrorMaster>()
                .AnyAsync(x =>
                    x.ErrorId != excludeId &&
                    x.Active &&
                    x.ErrorName == errorName &&
                    x.ParentErrorId == parentErrorId,
                    ct);
        }
        public async Task<bool> ParentExistsAsync(int parentId, CancellationToken ct)
        {
            logger.LogInformation("STEP:[1] | ParentExistsAsync | ParentId: {ParentId}", parentId);

            return await context.Set<CAPAErrorMaster>()
                .AnyAsync(x => x.ErrorId == parentId && x.Active, ct);
        }
        public async Task<bool> HasChildrenAsync(int errorId, CancellationToken ct)
        {
            logger.LogInformation("STEP:[1] | HasChildrenAsync | ErrorId: {ErrorId}", errorId);

            return await context.Set<CAPAErrorMaster>()
                .AnyAsync(x => x.ParentErrorId == errorId && x.Active, ct);
        }
    }
}
