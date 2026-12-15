
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class SoftSkillsModuleRepository : ISoftSkillsModuleRepository
    {
        private readonly ConnectDBContext _context;
        private readonly DapperContext _dapperContext;

        public SoftSkillsModuleRepository(
            ConnectDBContext context,
            DapperContext dapperContext)
        {
            _context = context;
            _dapperContext = dapperContext;
        }

        public async Task<List<SoftSkillsModuleResponseDto>> GetModulesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .Where(x =>
                    x.ProcessTraining != null &&
                    x.ParentId == x.ProcessTraining &&
                    (x.VFlag == null || x.VFlag == 0) &&
                    x.Active == 1)
                .OrderBy(x => x.Training)
                .Select(x => new SoftSkillsModuleResponseDto
                {
                    VId = x.VId,
                    Training = x.Training ?? string.Empty,
                    ProcessTraining = x.ProcessTraining,
                    ParentId = x.ParentId,
                    Active = x.Active
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<int> SaveModuleAsync(
            int vId,
            int processId,
            string training,
            CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@VId", vId);
            parameters.Add("@ProcessId", processId);
            parameters.Add("@Training", training);

            var result = await _dapperContext
                .ExecuteStoredProcedureSingleAsync<SoftSkillsModuleResponseDto>(
                    StoredProcedureNames.SoftSkills.sp_Save_TDS_Module_Dig,
                    parameters,
                    cancellationToken);

            return result?.VId ?? 0;
        }

        public async Task<TdsMenuListMaster?> GetTrackedModuleByIdAsync(
    int vId,
    CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsTracking()
                .FirstOrDefaultAsync(x =>
                    x.VId == vId &&
                    x.ProcessTraining != null &&
                    x.ParentId == x.ProcessTraining &&
                    (x.VFlag == null || x.VFlag == 0),
                    cancellationToken);
        }

        public async Task<bool> IsDuplicateModuleAsync(
    int processId,
    string training,
    int excludeVId,
    CancellationToken cancellationToken = default)
        {
            var normalizedName = training.Trim().ToUpperInvariant();

            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .AnyAsync(x =>
                    x.ProcessTraining == processId &&
                    x.ParentId == processId &&
                    (x.VFlag == null || x.VFlag == 0) &&
                    x.Active == 1 &&
                    x.VId != excludeVId &&
                    x.Training != null &&
                    x.Training.Trim().ToUpper() == normalizedName,
                    cancellationToken);
        }
    }
}
