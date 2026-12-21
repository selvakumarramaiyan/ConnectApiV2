using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class SoftSkillsTrainingGridRepository(DapperContext dapperContext,
        ILogger<SoftSkillsTrainingGridRepository> logger) : ISoftSkillsTrainingGridRepository
    {
        public async Task<PagedResponseDto<T>> GetGridAsync<T>(string gridType, int page, int pageSize, string? search, string? sortBy,
            string? sortDirection, bool? active, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            logger.LogInformation("STEP:[1] | {Operation} | GridType: {GridType}, Page: {Page}, PageSize: {PageSize}", operationName, gridType, page, pageSize);

            var parameters = new DynamicParameters();
            parameters.Add("@GridType", gridType, DbType.String);
            parameters.Add("@Page", page, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@Search", search, DbType.String);
            parameters.Add("@SortBy", sortBy, DbType.String);
            parameters.Add("@SortDirection", sortDirection, DbType.String);
            parameters.Add("@Active", active ?? null, DbType.Boolean);

            using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(StoredProcedureNames.SoftSkills.sp_GetSoftSkillsTrainingGrid_Dig,
                    parameters, cancellationToken);

            // Result 1: Grid records
            var items = (await result.ReadAsync<T>()).ToList();

            // Result 2: Total count
            var totalCount = await result.ReadFirstAsync<int>();

            // Result 3: Column configuration
            var columns = (await result.ReadAsync<GridColumnDto>()).ToList();

            // Result 4: Action configuration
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

            // Result 5: Filter configuration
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

            logger.LogInformation("STEP:[2] | {Operation} | GridType: {GridType}, Items: {Items}, TotalCount: {TotalCount}", operationName, gridType, items.Count, totalCount);

            return new PagedResponseDto<T>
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
