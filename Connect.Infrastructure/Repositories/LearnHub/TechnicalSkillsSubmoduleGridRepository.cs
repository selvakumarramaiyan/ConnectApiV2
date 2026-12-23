using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Connect.Infrastructure.Repositories.LearnHub;

public sealed class TechnicalSkillsSubmoduleGridRepository(
    DapperContext dapperContext,
    ILogger<TechnicalSkillsSubmoduleGridRepository> logger)
    : ITechnicalSkillsSubmoduleGridRepository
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

        var parameters = new
        {
            request.Page,
            request.PageSize,
            request.Search,
            request.SortBy,
            request.SortDirection,
            request.Active,
            request.ProcessId,
            request.ModuleVId
        };

        using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
            StoredProcedureNames.TechnicalSkills.sp_GetTechnicalSkillsSubmoduleGrid_Dig,
            parameters,
            cancellationToken);

        var items = (await result
            .ReadAsync<TechnicalSkillsSubmoduleResponseDto>()).ToList();

        var count = await result.ReadFirstAsync<int>();

        var columns = (await result.ReadAsync<GridColumnDto>()).ToList();

        var actions = (await result.ReadAsync<GridActionRow>())
            .Select(row => new GridActionDto
            {
                FieldName = row.FieldName,
                Label = row.Label,
                Type = row.Type,
                Method = row.Method,
                Icon = row.Icon,
                Variant = row.Variant ?? "default",
                HideWhen = string.IsNullOrWhiteSpace(row.HideWhenField)
                    ? null
                    : new ActionHideWhenDto
                    {
                        Field = row.HideWhenField,
                        Value = row.HideWhenEquals
                    }
            }).ToList();

        var filters = (await result.ReadAsync<GridFilterDto>()).ToList();

        logger.LogInformation(
            "STEP:[4] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Total: {Total}",
            actorUserId, traceId, count);

        return new PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>
        {
            Items = items,
            TotalCount = count,
            Page = request.Page,
            PageSize = request.PageSize,
            Columns = columns,
            Actions = actions,
            Filters = filters
        };
    }
}