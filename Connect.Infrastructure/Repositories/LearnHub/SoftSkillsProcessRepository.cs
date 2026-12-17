
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class SoftSkillsProcessRepository : ISoftSkillsProcessRepository
    {
        private readonly ConnectDBContext _context;
        private readonly ILogger<SoftSkillsProcessRepository> _logger;
        private readonly DapperContext _dapperContext;

        public SoftSkillsProcessRepository(ConnectDBContext context,ILogger<SoftSkillsProcessRepository> logger, DapperContext dapperContext)
        {
            _context = context;
            _logger = logger;
            _dapperContext = dapperContext;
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

        public async Task<SoftSkillsDeleteResultDto?> DeleteAsync(string deleteType,int vId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "STEP:[1] | DeleteAsync | Executing TDS menu hierarchy deletion. DeleteType: {DeleteType}, VId: {VId}",
                deleteType,
                vId);

            var parameters = new DynamicParameters();

            parameters.Add("@DeleteType", deleteType, DbType.String, size: 20);
            parameters.Add("@Id", vId, DbType.Int32);

            var result = await _dapperContext.ExecuteStoredProcedureSingleAsync<SoftSkillsDeleteResultDto>(
                StoredProcedureNames.SoftSkills.sp_DeleteTDSMenuHierarchy_Dig,
                parameters,
                cancellationToken);

            _logger.LogInformation(
                "STEP:[2] | DeleteAsync | Stored procedure execution completed. DeleteType: {DeleteType}, VId: {VId}, Success: {Success}",
                deleteType,
                vId,
                result?.Success);

            return result;
        }
    }
}
