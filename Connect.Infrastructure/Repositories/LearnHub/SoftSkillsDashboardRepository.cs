using Connect.Application.Common.Helpers;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class SoftSkillsDashboardRepository(DapperContext dapperContext, 
        ILogger<SoftSkillsDashboardRepository> logger) : ISoftSkillsDashboardRepository
    {

        public async Task<SoftSkillsDashboardResponseDto> GetDashboardAsync(int userId, int trackedProcessId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetDashboardAsync | UserId: {UserId}, TrackedProcessId: {TrackedProcessId}", userId, trackedProcessId);

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@TrackedProcessId", trackedProcessId, DbType.Int32);

            var response = await dapperContext.ExecuteStoredProcedureSingleAsync<SoftSkillsDashboardResponseDto>(StoredProcedureNames.SoftSkills.sp_Get_TDS_Dashboard_Dig, parameters, cancellationToken);

            if (response is null)
                throw new DataException("Dashboard summary SP did not return the expected summary record.");

            logger.LogInformation(
                "STEP:[2] | GetDashboardAsync | Dashboard retrieved. UserId: {UserId}, Required: {Required}, Completed: {Completed}, Pending: {Pending}",
                userId, response.RequiredVideos, response.CompletedVideos, response.PendingVideos);

            return response;
        }

        public async Task<PagedResponseDto<SoftSkillsDashboardVideoResponseDto>> GetGridAsync(
            int userId, int trackedProcessId, int page, int pageSize,
            string? search, string? sortBy, string? sortDirection,
            bool? isCompleted, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetGridAsync | UserId: {UserId}, TrackedProcessId: {TrackedProcessId}, Page: {Page}, PageSize: {PageSize}",
                userId, trackedProcessId, page, pageSize);

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@TrackedProcessId", trackedProcessId, DbType.Int32);
            parameters.Add("@Page", page, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@Search", search, DbType.String, size: 200);
            parameters.Add("@SortBy", sortBy, DbType.String, size: 50);
            parameters.Add("@SortDirection", sortDirection, DbType.String, size: 4);
            parameters.Add("@IsCompleted", isCompleted, DbType.Boolean);

            using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                StoredProcedureNames.SoftSkills.sp_Get_TDS_DashboardVideoGrid_Dig,
                parameters, cancellationToken);

            // Result 1: Video records
            var items = (await result.ReadAsync<SoftSkillsDashboardVideoResponseDto>())
                .ToList();

            // Result 2: Total count
            var totalCount = await result.ReadSingleAsync<int>();

            // Result 3: Grid columns
            var columns = (await result.ReadAsync<GridColumnDto>())
                .ToList();

            // Result 4: Grid actions (empty for Dashboard)
            var actionRows = (await result.ReadAsync<GridActionRow>()).ToList();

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
            var filterRows = (await result.ReadAsync<GridFilterRow>())
                .ToList();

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

            logger.LogInformation(
                "STEP:[2] | GetGridAsync | Grid retrieved. Items: {ItemCount}, TotalCount: {TotalCount}, Columns: {ColumnCount}, Actions: {ActionCount}, Filters: {FilterCount}",
                items.Count, totalCount, columns.Count, actions.Count, filters.Count);

            return new PagedResponseDto<SoftSkillsDashboardVideoResponseDto>
            {
                Items = items,
                Columns = columns,
                Actions = actions,
                Filters = filters,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

    }
}
