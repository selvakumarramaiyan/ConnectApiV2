using System.Linq.Expressions;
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

            var query = Modules.AsNoTracking()
                .Where(x => (x.Path == null || x.Path != "") && x.Active != null && x.Active != 0);

            if (processId.HasValue)
                query = query.Where(x => x.ProcessTraining == processId.Value);

            var modules = await query
                .OrderBy(x => x.Training)
                .Select(Projection()).ToListAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetAllAsync | Count: {Count}", modules.Count);
            return modules;
        }

        public async Task<TechnicalSkillsModuleResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | VId: {VId}", vId);

            var module = await Modules.AsNoTracking()
                .Where(x => x.VId == vId)
                .Select(Projection()).FirstOrDefaultAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetByIdAsync | Found: {Found}", module is not null);
            return module;
        }

        public Task<TechnicalSkillsMenuListMaster?> GetTrackedAsync(int vId, CancellationToken cancellationToken)
        {
            return Modules.FirstOrDefaultAsync(x => x.VId == vId, cancellationToken);
        }

        public async Task AddAsync(TechnicalSkillsMenuListMaster entity, CancellationToken cancellationToken)
        {
            await context.TechnicalSkillsMenuListMasters.AddAsync(entity, cancellationToken);
        }

        private IQueryable<TechnicalSkillsMenuListMaster> Modules =>
            context.TechnicalSkillsMenuListMasters.Where(x => x.ProcessTraining != null && x.ModuleId == 0 && (x.VFlag == 0 || x.VFlag == null));

        private Expression<Func<TechnicalSkillsMenuListMaster, TechnicalSkillsModuleResponseDto>> Projection() =>
            x => new TechnicalSkillsModuleResponseDto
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
            };
    }
}
