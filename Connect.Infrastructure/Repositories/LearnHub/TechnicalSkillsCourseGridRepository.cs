using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Connect.Infrastructure.Repositories.LearnHub;

public sealed class TechnicalSkillsCourseGridRepository(
    DapperContext dapperContext,
    ILogger<TechnicalSkillsCourseGridRepository> logger) : ITechnicalSkillsCourseGridRepository
{
    private const int AccessDeniedError = 51200;

    public async Task<PagedResponseDto<TechnicalSkillsCourseResponseDto>> GetGridAsync(
        TechnicalSkillsCourseGridRequestDto request,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();
        logger.LogInformation(
            "STEP:[3] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | RoleId: {RoleId} | Page: {Page} | PageSize: {PageSize}",
            actorUserId, traceId, roleId, request.Page, request.PageSize);

        var parameters = new
        {
            LoggedInUserId = actorUserId,
            RoleId = roleId,
            request.Page,
            request.PageSize,
            request.Search,
            request.SortBy,
            request.SortDirection,
            request.Active,
            request.CourseStatus,
            request.ProcessId,
            request.ModuleVId,
            request.SubmoduleVId
        };

        try
        {
            using var grid = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                StoredProcedureNames.TechnicalSkills.sp_GetTechnicalSkillsCourseGrid_Dig,
                parameters, cancellationToken);

            var items = (await grid.ReadAsync<TechnicalSkillsCourseResponseDto>()).ToList();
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
                HideWhen = string.IsNullOrWhiteSpace(row.HideWhenField) ? null :
                    new ActionHideWhenDto { Field = row.HideWhenField, Value = row.HideWhenEquals }
            }).ToList();
            var filters = (await grid.ReadAsync<GridFilterDto>()).ToList();

            logger.LogInformation(
                "STEP:[4] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Total: {Total}",
                actorUserId, traceId, total);

            return new PagedResponseDto<TechnicalSkillsCourseResponseDto>
            {
                Items = items, Page = request.Page, PageSize = request.PageSize,
                TotalCount = total, Columns = columns, Actions = actions, Filters = filters
            };
        }
        catch (SqlException ex) when (ex.Number == AccessDeniedError)
        {
            logger.LogWarning("STEP:[4] | GetGridAsync | Access denied | ActorUserId: {ActorUserId} | TraceId: {TraceId}",
                actorUserId, traceId);
            throw new UnauthorizedAccessException("Course management access required.", ex);
        }
    }
}
