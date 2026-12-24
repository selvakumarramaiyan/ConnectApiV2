using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;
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

        var parameters = new DynamicParameters();
        parameters.Add("@GridType", gridType, DbType.String);
        parameters.Add("@Page", request.Page, DbType.Int32);
        parameters.Add("@PageSize", request.PageSize, DbType.Int32);
        parameters.Add("@Search", request.Search, DbType.String);
        parameters.Add("@SortBy", request.SortBy, DbType.String);
        parameters.Add("@SortDirection", request.SortDirection, DbType.String);
        parameters.Add("@Active", request.Active, DbType.Boolean);
        parameters.Add("@ProcessId", request.ProcessId, DbType.Int32);

        using var grid = await dapperContext.ExecuteStoredProcedureMultipleAsync(
            StoredProcedureNames.TechnicalSkills.sp_GetTechnicalSkillsTrainingGrid_Dig,
            parameters,
            cancellationToken);

        var page = await ReadGridAsync<T>(
            grid, request.Page, request.PageSize);

        logger.LogInformation(
            "STEP:[4] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Total: {Total}",
            actorUserId, traceId, page.TotalCount);
        return page;
    }

    // All Technical Skills grids use the same five result sets, in this order.
    internal static async Task<PagedResponseDto<T>> ReadGridAsync<T>(
        SqlMapper.GridReader grid, int page, int pageSize)
    {
        var items = (await grid.ReadAsync<T>()).ToList();
        var total = await grid.ReadFirstAsync<int>();
        var columns = (await grid.ReadAsync<GridColumnDto>()).ToList();
        var actions = (await grid.ReadAsync<GridActionRow>()).Select(row => new GridActionDto
        {
            FieldName = row.FieldName,
            Label = row.Label,
            Type = row.Type,
            Method = row.Method,
            Variant = row.Variant ?? "default",
            Icon = row.Icon,
            CssClass = row.CssClass,
            Width = row.Width,
            DateFormat = row.DateFormat,
            HideWhen = string.IsNullOrWhiteSpace(row.HideWhenField)
                ? null
                : new ActionHideWhenDto { Field = row.HideWhenField, Value = row.HideWhenEquals }
        }).ToList();
        var filters = (await grid.ReadAsync<GridFilterDto>()).ToList();

        return new PagedResponseDto<T>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize,
            Columns = columns,
            Actions = actions,
            Filters = filters
        };
    }
}
