using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories;

public sealed class AnalyticsByProcessorRepository(DapperContext dapperContext, ILogger<AnalyticsByProcessorRepository> logger) : IAnalyticsByProcessorRepository
{
    public Task<PagedResponseDto<AnalyticsByProcessorSummaryItemDto>> GetSummaryAsync(
        AnalyticsByProcessorReportRequestDto request, int actorUserId, string roleId,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync<AnalyticsByProcessorSummaryItemDto>("Summary", null, request, actorUserId, roleId, cancellationToken);

    public Task<PagedResponseDto<AnalyticsByProcessorDetailItemDto>> GetDetailsAsync(
        int employeeUserId, AnalyticsByProcessorReportRequestDto request, int actorUserId, string roleId,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync<AnalyticsByProcessorDetailItemDto>("Detail", employeeUserId, request, actorUserId, roleId, cancellationToken);

    private async Task<PagedResponseDto<T>> ExecuteAsync<T>(
        string reportType, int? employeeUserId, AnalyticsByProcessorReportRequestDto request,
        int actorUserId, string roleId, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "STEP:[3] | AnalyticsByProcessor SQL started | ReportType: {ReportType} | ActorUserId: {ActorUserId} | EmployeeUserId: {EmployeeUserId}",
            reportType, actorUserId, employeeUserId);

        var p = new DynamicParameters();
        p.Add("@ReportType", reportType, DbType.String, size: 10);
        p.Add("@LoggedInUserId", actorUserId, DbType.Int32);
        p.Add("@RoleId", roleId, DbType.String, size: 10);
        p.Add("@EmployeeUserId", employeeUserId, DbType.Int32);
        p.Add("@Month", request.Month, DbType.Int32);
        p.Add("@Year", request.Year, DbType.Int32);
        p.Add("@FromDate", request.FromDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
        p.Add("@ToDate", request.ToDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
        p.Add("@ProcessorId", request.ProcessorId, DbType.Int32);
        p.Add("@PracticeAreaId", request.PracticeAreaId, DbType.Int32);
        p.Add("@ReportingManagerId", request.ReportingManagerId, DbType.Int32);
        p.Add("@Shift", request.Shift, DbType.String, size: 50);
        p.Add("@Search", request.Search, DbType.String, size: 250);
        p.Add("@SortBy", reportType == "Detail" ? "Date" : request.SortBy, DbType.String, size: 30);
        p.Add("@SortDirection", request.SortDirection, DbType.String, size: 4);
        p.Add("@Page", request.Page, DbType.Int32);
        p.Add("@PageSize", request.PageSize, DbType.Int32);


        try
        {
            var storedProcedure =
                StoredProcedureNames.AnalyticsByProcessor
                    .sp_Get_EmployeeMonitorProductionReport_Dig;

            using var result =
                await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    storedProcedure,
                    p,
                    cancellationToken);

            // Result 1: CAPA records
            var items = (await result.ReadAsync<T>())
                .ToList();

            // Result 2: Total count
            var totalCount = await result.ReadFirstAsync<int>();

            // Result 3: Grid columns
            var columns = (await result.ReadAsync<GridColumnDto>())
                .ToList();

            // Result 4: Grid actions
            var actionRows = (await result.ReadAsync<GridActionRow>())
                .ToList();

            var actions = actionRows.Select(x => new GridActionDto
            {
                FieldName = x.FieldName,

                Label = x.Label,

                Type = x.Type,

                Method = x.Method,

                Variant = x.Variant ?? string.Empty,

                Icon = x.Icon ?? string.Empty,

                CssClass = x.CssClass,

                Width = x.Width,

                DateFormat = x.DateFormat,

                HideWhen = string.IsNullOrWhiteSpace(x.HideWhenField)
                    ? null
                    : new ActionHideWhenDto
                    {
                        Field = x.HideWhenField,
                        Value = x.HideWhenEquals
                    }
            }).ToList();

            // Result 5: Grid filters
            var filterRows = (await result.ReadAsync<GridFilterRow>()).ToList();

            var filters = filterRows.Select(x => new GridFilterDto
            {
                Field = x.Field,
                Label = x.Label,
                InputType = x.InputType,
                Format = x.Format,
                DropdownFunction = x.DropdownFunction,
                IsRequired = x.IsRequired,
                DefaultValue = x.DefaultValue
            }).ToList();

            // Result 6: Grid Totals
            var totalRow = await result.ReadFirstOrDefaultAsync<dynamic>();

            Dictionary<string, object?>? totals = totalRow is null
                ? null
                : ((IDictionary<string, object>)totalRow)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value is DBNull ? null : x.Value);

            logger.LogInformation(
                "STEP:[4] | Method: {Method} | ReportType: {ReportType} | " +
                "ActorUserId: {ActorUserId} | Rows: {Rows} | " +
                "TraceId: {TraceId}",
                nameof(ExecuteAsync),
                reportType,
                actorUserId,
                items.Count,
                System.Diagnostics.Activity.Current?.Id);

            return new PagedResponseDto<T>
            {
                Items = items,
                Totals = totals,
                Columns = columns,
                Actions = actions,
                Filters = filters,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
        catch (SqlException ex) when (ex.Number is 51001 or 51008)
        {
            logger.LogWarning(
                "STEP:[4] | Method: {Method} | Access denied | " +
                "UserId: {UserId} | ReportType: {ReportType}",
                nameof(ExecuteAsync),
                actorUserId,
                reportType);

            throw new UnauthorizedAccessException(
                "Employee Monitor access denied.", ex);
        }

        catch (SqlException ex) when (ex.Number is 51001 or 51008)
        {
            logger.LogWarning("STEP:[4] | AnalyticsByProcessor access denied | UserId: {UserId} | ReportType: {ReportType}",
                actorUserId, reportType);
            throw new UnauthorizedAccessException("Employee Monitor access denied.", ex);
        }
    }
}
