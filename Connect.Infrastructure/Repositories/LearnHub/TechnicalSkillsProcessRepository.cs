using System.Linq.Expressions;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class TechnicalSkillsProcessRepository(ConnectDBContext context,
        ILogger<TechnicalSkillsProcessRepository> logger) : ITechnicalSkillsProcessRepository
    {
        public async Task<List<TechnicalSkillsProcessResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | Fetching active training processes");

            var processes = await Processes.AsNoTracking()
                .Where(x => x.Active != null && x.Active != 0)
                .OrderBy(x => x.Training)
                .Select(Projection).ToListAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetAllAsync | Count: {Count}", processes.Count);
            return processes;
        }

        public async Task<TechnicalSkillsProcessResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | VId: {VId}", vId);

            return await Processes.AsNoTracking()
                .Where(x => x.VId == vId)
                .Select(Projection).FirstOrDefaultAsync(cancellationToken);
        }

        public Task<TechnicalSkillsMenuListMaster?> GetTrackedAsync(int vId, CancellationToken cancellationToken)
        {
            return Processes.FirstOrDefaultAsync(x => x.VId == vId, cancellationToken);
        }

        public async Task AddAsync(TechnicalSkillsMenuListMaster entity, CancellationToken cancellationToken)
        {
            await context.TechnicalSkillsMenuListMasters.AddAsync(entity, cancellationToken);
        }

        private IQueryable<TechnicalSkillsMenuListMaster> Processes =>
            context.TechnicalSkillsMenuListMasters.Where(x => x.ProcessTraining == null && x.Path == null && x.ParentId == null);

        private static readonly Expression<Func<TechnicalSkillsMenuListMaster, TechnicalSkillsProcessResponseDto>> Projection =
            x => new TechnicalSkillsProcessResponseDto
            {
                VId = x.VId,
                Training = x.Training ?? string.Empty,
                Active = x.Active ?? 0
            };
    }
}
