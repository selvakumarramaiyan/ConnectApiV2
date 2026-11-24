using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Domain.Entities.LearnHub.SoftSkills;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Connect.Infrastructure.Repositories.LearnHub.SoftSkills
{
    public class SoftSkillsModuleRepository : ISoftSkillsModuleRepository
    {
        private readonly ConnectDBContext _context;
        private readonly DapperContext _dapperContext;

        public SoftSkillsModuleRepository(ConnectDBContext context, DapperContext dapperContext)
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
                    x.Path == null &&
                    x.VideoId == null &&
                    x.Active != 0)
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

        public async Task<int> SaveModuleAsync(int vId, int processId, string training, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@VId", vId);
            parameters.Add("@ProcessId", processId);
            parameters.Add("@Training", training);

            var result = await _dapperContext.ExecuteStoredProcedureSingleAsync<SoftSkillsModuleResponseDto>(
                StoredProcedureNames.SoftSkills.sp_Save_TDS_Module_Dig,
                parameters,
                cancellationToken);

            return result?.VId ?? 0;
        }

        public async Task<TdsMenuListMaster?> GetTrackedModuleByIdAsync(int vId, CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsTracking()
                .FirstOrDefaultAsync(
                    x =>
                        x.VId == vId &&
                        x.ProcessTraining != null &&
                        x.ParentId == x.ProcessTraining &&
                        x.Path == null &&
                        x.VideoId == null,
                    cancellationToken);
        }

    }
}
