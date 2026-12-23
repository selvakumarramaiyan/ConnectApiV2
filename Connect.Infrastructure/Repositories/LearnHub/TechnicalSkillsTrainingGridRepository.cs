using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Connect.Infrastructure.Repositories.LearnHub;

public sealed class TechnicalSkillsTrainingGridRepository(
    DapperContext dapperContext,
    ILogger<TechnicalSkillsTrainingGridRepository> logger)
    : ITechnicalSkillsTrainingGridRepository
{
    public async Task<PagedResponseDto<T>> GetGridAsync<T>(
        string gridType,
        TechnicalSkillsTrainingGridRequestDto request,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[3] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Grid: {Grid} | Page: {Page} | PageSize: {PageSize}",
            actorUserId, traceId, gridType, request.Page, request.PageSize);

        var parameters = new
        {
            GridType = gridType,
            request.Page,
            request.PageSize,
            request.Search,
            request.SortBy,
            request.SortDirection,
            request.Active,
            request.ProcessId
        };

        using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
            StoredProcedureNames.TechnicalSkills.sp_GetTechnicalSkillsTrainingGrid_Dig,
            parameters,
            cancellationToken);

        var items = (await result.ReadAsync<T>()).ToList();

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
            "STEP:[4] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Grid: {Grid} | Total: {Total}",
            actorUserId, traceId, gridType, count);

        return new PagedResponseDto<T>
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