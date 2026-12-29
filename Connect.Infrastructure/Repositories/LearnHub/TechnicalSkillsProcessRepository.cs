using System.Linq.Expressions;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using System.Data;
using System.Diagnostics;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class TechnicalSkillsProcessRepository(
    ConnectDBContext context, DapperContext dapperContext, ILogger<TechnicalSkillsProcessRepository> logger): ITechnicalSkillsProcessRepository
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

        public async Task<bool> DeleteHierarchyAsync(
            string deleteType,
            int vId,
            CancellationToken cancellationToken)
            {
                    var traceId = Activity.Current?.TraceId.ToString();

                    logger.LogInformation(
                        "STEP:[3] | DeleteHierarchyAsync | DeleteType: {DeleteType} | VId: {VId} | TraceId: {TraceId}",
                        deleteType, vId, traceId);

                    var parameters = new DynamicParameters();

                    parameters.Add("@DeleteType", deleteType, DbType.AnsiString, size: 20);
                    parameters.Add("@VId", vId, DbType.Int32);

                    var success = await dapperContext.ExecuteStoredProcedureSingleAsync<bool>(
                        StoredProcedureNames.TechnicalSkills.sp_DeleteTechnicalSkillsHierarchy_Dig, parameters, cancellationToken);

                    logger.LogInformation(
                        "STEP:[4] | DeleteHierarchyAsync | DeleteType: {DeleteType} | VId: {VId} | Success: {Success} | TraceId: {TraceId}",
                        deleteType, vId, success, traceId);

                    return success;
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
