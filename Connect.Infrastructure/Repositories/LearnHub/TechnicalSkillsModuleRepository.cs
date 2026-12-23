using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class TechnicalSkillsModuleRepository(ConnectDBContext context,
        ILogger<TechnicalSkillsModuleRepository> logger) : ITechnicalSkillsModuleRepository
    {
        public async Task<List<TechnicalSkillsModuleResponseDto>> GetAllAsync(int? processId = null, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | ProcessId: {ProcessId}", processId);

            var query = context.TechnicalSkillsMenuListMasters.AsNoTracking()
                .Where(x => x.ProcessTraining != null && x.ModuleId == 0 &&
                    (x.VFlag == 0 || x.VFlag == null) &&
                    (x.Path == null || x.Path != "") && x.Active != null && x.Active != 0);

            if (processId.HasValue)
                query = query.Where(x => x.ProcessTraining == processId.Value);

            var modules = await query
                .OrderBy(x => x.Training)
                .Select(x => new TechnicalSkillsModuleResponseDto
                {
                    VId = x.VId,
                    Training = x.Training ?? string.Empty,
                    ProcessTraining = x.ProcessTraining!.Value,
                    ProcessName = context.TechnicalSkillsMenuListMasters
                        .Where(p => p.VId == x.ProcessTraining && p.ProcessTraining == null &&
                            p.Path == null && p.ParentId == null)
                        .Select(p => p.Training)
                        .FirstOrDefault() ?? string.Empty,
                    Active = x.Active ?? 0
                }).ToListAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetAllAsync | Count: {Count}", modules.Count);
            return modules;
        }

        public async Task<TechnicalSkillsModuleResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | VId: {VId}", vId);

            var module = await context.TechnicalSkillsMenuListMasters.AsNoTracking()
                .Where(x => x.VId == vId && x.ProcessTraining != null &&
                    x.ModuleId == 0 && (x.VFlag == 0 || x.VFlag == null))
                .Select(x => new TechnicalSkillsModuleResponseDto
                {
                    VId = x.VId,
                    Training = x.Training ?? string.Empty,
                    ProcessTraining = x.ProcessTraining!.Value,
                    ProcessName = context.TechnicalSkillsMenuListMasters
                        .Where(p => p.VId == x.ProcessTraining && p.ProcessTraining == null &&
                            p.Path == null && p.ParentId == null)
                        .Select(p => p.Training)
                        .FirstOrDefault() ?? string.Empty,
                    Active = x.Active ?? 0
                }).FirstOrDefaultAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetByIdAsync | Found: {Found}", module is not null);
            return module;
        }

        public async Task<TechnicalSkillsModuleResponseDto> AddAsync(int processId, string training, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | ProcessId: {ProcessId}", processId);

            var module = new TechnicalSkillsMenuListMaster
            {
                Training = training,
                ProcessTraining = processId,
                ParentId = processId,
                ModuleId = 0,
                OrderId = 0,
                Path = null,
                VideoId = null,
                VFlag = null,
                GrandParentId = null,
                Description = null,
                IsMail = 0,
                Active = 1,
                IsCompleted = 0
            };

            await context.TechnicalSkillsMenuListMasters.AddAsync(module, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | AddAsync | Created VId: {VId}", module.VId);

            return (await GetByIdAsync(module.VId, cancellationToken))!;
        }

        public async Task<TechnicalSkillsModuleResponseDto?> UpdateAsync(int vId, int processId, string training,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | UpdateAsync | VId: {VId}, ProcessId: {ProcessId}", vId, processId);

            var module = await context.TechnicalSkillsMenuListMasters.FirstOrDefaultAsync(x =>
                x.VId == vId && x.ProcessTraining != null && x.ModuleId == 0 &&
                (x.VFlag == 0 || x.VFlag == null) && x.Active != null && x.Active != 0, cancellationToken);

            if (module is null) return null;

            module.Training = training;
            module.ProcessTraining = processId;
            module.ParentId = processId;

            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | UpdateAsync | Updated VId: {VId}", vId);
            return await GetByIdAsync(vId, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteAsync | VId: {VId}", vId);

            var module = await context.TechnicalSkillsMenuListMasters.FirstOrDefaultAsync(x =>
                x.VId == vId && x.ProcessTraining != null && x.ModuleId == 0 &&
                (x.VFlag == 0 || x.VFlag == null), cancellationToken);

            if (module is null) return false;

            if (module.Active != 0)
            {
                module.Active = 0;
                await context.SaveChangesAsync(cancellationToken);
            }

            logger.LogInformation("STEP:[2] | DeleteAsync | Completed. VId: {VId}", vId);
            return true;
        }
    }
}
