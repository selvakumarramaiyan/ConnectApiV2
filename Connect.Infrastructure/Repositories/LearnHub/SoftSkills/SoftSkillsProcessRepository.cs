using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Domain.Entities.LearnHub.SoftSkills;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Repositories.LearnHub.SoftSkills
{
    public class SoftSkillsProcessRepository : ISoftSkillsProcessRepository
    {
        private readonly ConnectDBContext _context;

        public SoftSkillsProcessRepository(ConnectDBContext context)
        {
            _context = context;
        }

        public async Task<List<SoftSkillsProcessResponseDto>> GetProcessesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .Where(x =>
                    x.ProcessTraining == null &&
                    x.Path == null &&
                    x.ParentId == null &&
                    x.Active.HasValue &&
                    x.Active.Value != 0)
                .OrderBy(x => x.Training)
                .Select(x => new SoftSkillsProcessResponseDto
                {
                    VId = x.VId,
                    Training = x.Training ?? string.Empty,
                    Active = x.Active
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<TdsMenuListMaster?> GetTrackedProcessByIdAsync(int vId, CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .FirstOrDefaultAsync(
                    x => x.VId == vId
                         && x.ProcessTraining == null
                         && x.ParentId == null
                         && x.Path == null,
                    cancellationToken);
        }

        public async Task AddProcessAsync(TdsMenuListMaster process, CancellationToken cancellationToken = default)
        {
            await _context.TdsMenuListsMaster.AddAsync(process, cancellationToken);
        }
    }
}
