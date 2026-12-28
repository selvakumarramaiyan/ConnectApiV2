using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Diagnostics;
using Connect.Application.Common.Exceptions;
using Microsoft.Data.SqlClient;

namespace Connect.Infrastructure.Repositories.LearnHub;

public sealed class TechnicalSkillsSubmoduleRepository(
    ConnectDBContext context,
    DapperContext dapperContext,
    ILogger<TechnicalSkillsSubmoduleRepository> logger)
    : ITechnicalSkillsSubmoduleRepository
{
    public async Task<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>
        GetGridAsync(
            TechnicalSkillsSubmoduleGridRequestDto request,
            int actorUserId,
            CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[3] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Page: {Page} | PageSize: {PageSize} | ProcessId: {ProcessId} | ModuleVId: {ModuleVId}",
            actorUserId, traceId, request.Page, request.PageSize,
            request.ProcessId, request.ModuleVId);

        var parameters = new DynamicParameters();
        parameters.Add("@Page", request.Page, DbType.Int32);
        parameters.Add("@PageSize", request.PageSize, DbType.Int32);
        parameters.Add("@Search", request.Search, DbType.String);
        parameters.Add("@SortBy", request.SortBy, DbType.String);
        parameters.Add("@SortDirection", request.SortDirection, DbType.String);
        parameters.Add("@Active", request.Active, DbType.Boolean);
        parameters.Add("@ProcessId", request.ProcessId, DbType.Int32);
        parameters.Add("@ModuleVId", request.ModuleVId, DbType.Int32);

        using var grid = await dapperContext.ExecuteStoredProcedureMultipleAsync(
            StoredProcedureNames.TechnicalSkills.sp_GetTechnicalSkillsSubmoduleGrid_Dig,
            parameters,
            cancellationToken);

        var page = await TechnicalSkillsTrainingGridRepository.ReadGridAsync<TechnicalSkillsSubmoduleResponseDto>(
            grid, request.Page, request.PageSize);

        logger.LogInformation(
            "STEP:[4] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Total: {Total}",
            actorUserId, traceId, page.TotalCount);
        return page;
    }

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

    public async Task<TechnicalSkillsSubmoduleResponseDto?> SaveAsync(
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
        parameters.Add("@VId", request.VId);
        parameters.Add("@ProcessId", request.ProcessId);
        parameters.Add("@ModuleVId", request.ModuleVId);
        parameters.Add("@Training", request.Training);

        var result = await dapperContext.ExecuteStoredProcedureSingleAsync<TechnicalSkillsSubmoduleResponseDto>(
            StoredProcedureNames.TechnicalSkills.sp_SaveTechnicalSkillsSubmodule_Dig,
            parameters, cancellationToken);

        logger.LogInformation(
            "STEP:[4] | SaveAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
            actorUserId, traceId, result?.VId);
        return result;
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
