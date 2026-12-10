
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class SoftSkillsProcessRepository : ISoftSkillsProcessRepository
    {
        private readonly ConnectDBContext _context;

        public SoftSkillsProcessRepository(ConnectDBContext context)
        {
            _context = context;
        }

        public async Task<List<SoftSkillsProcessResponseDto>> GetProcessesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .Where(x =>
                    x.ProcessTraining == null &&
                    x.ParentId == null &&
                    x.Active == 1)
                .OrderBy(x => x.Training)
                .Select(x => new SoftSkillsProcessResponseDto
                {
                    VId = x.VId,
                    Training = x.Training ?? string.Empty,
                    Active = x.Active
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<TdsMenuListMaster?> GetTrackedProcessByIdAsync(
            int vId,
            CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsTracking()
                .FirstOrDefaultAsync(x =>
                    x.VId == vId &&
                    x.ProcessTraining == null &&
                    x.ParentId == null,
                    cancellationToken);
        }

        public async Task AddProcessAsync(
            TdsMenuListMaster process,
            CancellationToken cancellationToken = default)
        {
            await _context.TdsMenuListsMaster
                .AddAsync(process, cancellationToken);
        }

        public async Task<bool> DeleteProcessAsync(
            int vId,
            CancellationToken cancellationToken = default)
        {
            var affectedRows = await _context.TdsMenuListsMaster
                .Where(x =>
                    x.VId == vId &&
                    x.ProcessTraining == null &&
                    x.ParentId == null &&
                    x.Active == 1)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(x => x.Active, 0),
                    cancellationToken);

            return affectedRows > 0;
        }

        public async Task<bool> ProcessExistsAsync(
            int vId,
            CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .AnyAsync(x =>
                    x.VId == vId &&
                    x.ProcessTraining == null &&
                    x.ParentId == null &&
                    x.Active == 1,
                    cancellationToken);
        }

        public async Task<bool> IsDuplicateProcessAsync(
            string training,
            int excludeVId,
            CancellationToken cancellationToken = default)
        {
            var normalizedName = training.Trim().ToUpperInvariant();

            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .AnyAsync(x =>
                    x.ProcessTraining == null &&
                    x.ParentId == null &&
                    x.Active == 1 &&
                    x.VId != excludeVId &&
                    x.Training != null &&
                    x.Training.Trim().ToUpper() == normalizedName,
                    cancellationToken);
        }
    }
}
