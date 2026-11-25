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
    public class SoftSkillsSubprocessRepository : ISoftSkillsSubprocessRepository
    {
        private readonly ConnectDBContext _context;
        private readonly DapperContext _dapperContext;

        public SoftSkillsSubprocessRepository(ConnectDBContext context, DapperContext dapperContext)
        {
            _context = context;
            _dapperContext = dapperContext;
        }

        public async Task<List<SoftSkillsSubprocessResponseDto>> GetSubprocessesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .Where(x =>
                    x.ProcessTraining != null &&
                    x.Path != null &&
                    x.VFlag != null &&
                    x.Active != null &&
                    x.Active != 0)
                .OrderBy(x => x.Training)
                .Select(x => new SoftSkillsSubprocessResponseDto
                {
                    VId = x.VId,
                    Training = x.Training ?? string.Empty,
                    ProcessTraining = x.ProcessTraining,
                    ParentId = x.ParentId,
                    Path = x.Path,
                    VideoId = x.VideoId,
                    VFlag = x.VFlag,
                    OrderId = x.OrderId,
                    Active = x.Active
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<SoftSkillsModuleResponseDto>> GetModulesByProcessAsync(
            int processId,
            CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .Where(x =>
                    x.ProcessTraining == processId &&
                    x.ParentId == processId &&
                    x.Path == null &&
                    x.VideoId == null &&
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

        public async Task<SoftSkillsSubprocessResultDto> SaveSubprocessAsync(int vId, int processId, int? moduleId, string training,
            bool isVideo, string? videoId, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@VId", vId);
            parameters.Add("@ProcessId", processId);
            parameters.Add("@ModuleId", moduleId);
            parameters.Add("@Training", training);
            parameters.Add("@IsVideo", isVideo);
            parameters.Add("@VideoId", videoId);

            var result = await _dapperContext
                .ExecuteStoredProcedureSingleAsync<SoftSkillsSubprocessResponseDto>(
                    StoredProcedureNames.SoftSkills.sp_Save_TDS_Subprocess_Dig,
                    parameters,
                    cancellationToken);

            return new SoftSkillsSubprocessResultDto
            {
                VId = result?.VId ?? 0,
                ResultCode = result is not null ? 1 : 0
            };
        }

        public async Task<TdsMenuListMaster?> GetTrackedSubprocessByIdAsync(int vId, CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsTracking()
                .FirstOrDefaultAsync(
                    x =>
                        x.VId == vId &&
                        x.ProcessTraining != null &&
                        x.ParentId != null &&
                        x.Path != null &&
                        x.VFlag != null,
                    cancellationToken);
        }
    }
}
