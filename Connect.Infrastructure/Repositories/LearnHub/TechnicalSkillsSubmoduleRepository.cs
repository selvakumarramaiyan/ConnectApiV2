using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Diagnostics;

namespace Connect.Infrastructure.Repositories.LearnHub;

public sealed class TechnicalSkillsSubmoduleRepository(
    ConnectDBContext context,
    DapperContext dapperContext,
    ILogger<TechnicalSkillsSubmoduleRepository> logger)
    : ITechnicalSkillsSubmoduleRepository
{
    public async Task<TechnicalSkillsSubmoduleResponseDto?> GetByIdAsync(
        int vId,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[3] | GetByIdAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
            actorUserId, traceId, vId);

        var records = context.TechnicalSkillsMenuListMasters
            .AsNoTracking();

        var result = await records
            .Where(x => x.VId == vId &&
                        x.Path == null &&
                        x.OrderId == 0 &&
                        x.ModuleId.HasValue &&
                        x.ModuleId != 0 &&
                        x.Active.HasValue)
            .Select(x => new TechnicalSkillsSubmoduleResponseDto
            {
                VId = x.VId,
                SubmoduleName = x.Training ?? string.Empty,
                ProcessId = x.ProcessTraining,

                ProcessName = records
                    .Where(p => p.VId == x.ProcessTraining)
                    .Select(p => p.Training)
                    .FirstOrDefault() ?? string.Empty,

                ModuleVId = x.ParentId,

                ModuleName = records
                    .Where(m => m.VId == x.ParentId)
                    .Select(m => m.Training)
                    .FirstOrDefault() ?? string.Empty,

                ModuleId = x.ModuleId ?? 0,
                Active = x.Active == 0 ? 0 : 1
            })
            .FirstOrDefaultAsync(cancellationToken);

        logger.LogInformation(
            "STEP:[4] | GetByIdAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Found: {Found}",
            actorUserId, traceId, result != null);

        return result;
    }

    public async Task<int> SaveAsync(
        TechnicalSkillsSubmoduleRequestDto request,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[3] | SaveAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId} | ProcessId: {ProcessId} | ModuleVId: {ModuleVId}",
            actorUserId, traceId, request.VId,
            request.ProcessId, request.ModuleVId);

        var parameters = new DynamicParameters();

        parameters.Add("@VId", request.VId, DbType.Int32);
        parameters.Add("@Training", request.Training, DbType.String);
        parameters.Add("@ProcessId", request.ProcessId, DbType.Int32);
        parameters.Add("@ModuleVId", request.ModuleVId, DbType.Int32);

        parameters.Add(
            "@ResultVId",
            dbType: DbType.Int32,
            direction: ParameterDirection.Output);

        try
        {
            await dapperContext.ExecuteStoredProcedureNonQueryAsync(
                StoredProcedureNames.TechnicalSkills.sp_SaveTechnicalSkillsSubmodule_Dig,
                parameters,
                cancellationToken);
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
            when (ex.Number is 51101 or 51102 or 51103 or 51104 or 51106)
        {
            var message = ex.Number switch
            {
                51101 => "Invalid submodule or parent ID.",
                51102 => "Enter a submodule name of up to 100 characters.",
                51103 => "Active process not found.",
                51104 => "Active module not found under this process.",
                _ => "Active submodule not found under these parents. Only renaming is supported."
            };
            logger.LogWarning("STEP:[4] | SaveAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | SQL error: {Number}",
                actorUserId, traceId, ex.Number);
            throw new Connect.Application.Common.Models.SubmoduleSaveException(
                message, ex.Number is 51103 or 51104 or 51106, ex);
        }


        var resultVId = parameters.Get<int>("@ResultVId");

        logger.LogInformation(
            "STEP:[4] | SaveAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | ResultVId: {ResultVId}",
            actorUserId, traceId, resultVId);

        return resultVId;
    }

    public async Task<bool> DeleteAsync(
        int vId,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[3] | DeleteAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
            actorUserId, traceId, vId);

        var affectedRows = await context.TechnicalSkillsMenuListMasters
            .Where(x => x.VId == vId &&
                        x.Path == null &&
                        x.OrderId == 0 &&
                        x.ModuleId.HasValue &&
                        x.ModuleId != 0 &&
                        x.Active.HasValue &&
                        x.Active != 0)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Active, (int?)0),
                cancellationToken);

        logger.LogInformation(
            "STEP:[4] | DeleteAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | AffectedRows: {AffectedRows}",
            actorUserId, traceId, affectedRows);

        return affectedRows > 0;
    }
}