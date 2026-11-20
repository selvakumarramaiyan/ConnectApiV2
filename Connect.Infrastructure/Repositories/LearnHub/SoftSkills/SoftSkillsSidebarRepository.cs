using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Domain.Entities.LearnHub.SoftSkills;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Repositories.LearnHub.SoftSkills
{
    public class SoftSkillsSidebarRepository : ISoftSkillsSidebarRepository
    {
        private readonly ConnectDBContext _context;

        public SoftSkillsSidebarRepository(ConnectDBContext context)
        {
            _context = context;
        }

        public async Task<List<TdsMenuListMaster>> GetSidebarAsync(CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .Where(x => x.Active == 1)
                .Select(x => new TdsMenuListMaster
                {
                    VId = x.VId,
                    Training = x.Training,
                    ProcessTraining = x.ProcessTraining,
                    VideoId = x.VideoId,
                    VFlag = x.VFlag,
                    OrderId = x.OrderId,
                    ModuleId = x.ModuleId,
                    ParentId = x.ParentId,
                    Active = x.Active
                })
                .OrderBy(x => x.VId)
                .ToListAsync(cancellationToken);
        }
    }
}
