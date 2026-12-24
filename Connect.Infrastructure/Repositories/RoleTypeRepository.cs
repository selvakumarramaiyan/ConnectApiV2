using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories
{
    public sealed class RoleTypeRepository(ConnectDBContext context, DapperContext dapperContext, 
        IMapper mapper, ILogger<RoleTypeRepository> logger) : IRoleTypeRepository
    {
        public async Task AddAsync(RoleType role, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Adding role type entity.");

            await context.RoleTypes.AddAsync(role, cancellationToken);
        }

        public Task<RoleType?> GetTrackedByIdAsync(int roleId, bool activeOnly, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedByIdAsync | RoleId: {RoleId}, ActiveOnly: {ActiveOnly}", roleId, activeOnly);

            return context.RoleTypes
                .Where(x => x.RoleId == roleId)
                .Where(x => !activeOnly || x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> ExistsByNameAsync(string roleName, int? excludeId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | ExistsByNameAsync | RoleName: {RoleName}, ExcludeId: {ExcludeId}", roleName, excludeId);

            return context.RoleTypes
                .AsNoTracking()
                .AnyAsync(x => x.RoleName == roleName && (excludeId == null || x.RoleId != excludeId), cancellationToken);
        }

        public async Task<PagedResponseDto<RoleTypeResponseDto>> GetGridAsync(int page, 
            int pageSize, string? search, string? sortBy, string? sortDirection,
            bool? active = true, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[6] | GetGridAsync | Fetching role types grid. " +
                "Page: {Page}, PageSize: {PageSize}, Active: {Active}",
                page, pageSize, active);

            try
            {
                var parameters = new DynamicParameters();

                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);
                parameters.Add("@Search", search, DbType.String, size: 200);

                parameters.Add("@SortBy",
                    string.IsNullOrWhiteSpace(sortBy) ? "RoleName" : sortBy,
                    DbType.String, size: 50);

                parameters.Add("@SortDirection",
                    string.IsNullOrWhiteSpace(sortDirection) ? "ASC" : sortDirection,
                    DbType.String, size: 4);

                parameters.Add("@Active", 
                    active == true ? true : (object)DBNull.Value,
                    DbType.Boolean);

                logger.LogInformation("STEP:[7] | GetGridAsync | Executing stored procedure. " +
                    "StoredProcedure: {StoredProcedure}",
                    StoredProcedureNames.RoleTypes.SP_GetRoleTypesGrid_Dig);

                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                        StoredProcedureNames.RoleTypes.SP_GetRoleTypesGrid_Dig,
                        parameters, cancellationToken);

                // Result 1: Role type records.
                var roleTypeDtos = (await result.ReadAsync<RoleTypeResponseDto>()).ToList();

                // Result 2: Total count.
                var totalCount = await result.ReadFirstAsync<int>();

                // Result 3: Grid columns.
                var columns = (await result.ReadAsync<GridColumnDto>()).ToList();

                // Result 4: Grid actions.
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

                // Result 5: Grid filters.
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

                logger.LogInformation("STEP:[8] | GetGridAsync | Result sets read. " +
                    "Roles: {RoleCount}, TotalCount: {TotalCount}, " +
                    "Columns: {ColumnCount}, Actions: {ActionCount}, " +
                    "Filters: {FilterCount}",
                    roleTypeDtos.Count, totalCount, columns.Count,
                    actions.Count, filters.Count);

                return new PagedResponseDto<RoleTypeResponseDto>
                {
                    Items = roleTypeDtos,
                    Columns = columns,
                    Actions = actions,
                    Filters = filters,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "STEP:[9] | GetGridAsync | Error fetching role types grid data.");
                throw;
            }
        }

        public Task<List<RoleTypeResponseDto>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | IncludeInactive: {IncludeInactive}", includeInactive);

            return context.RoleTypes
                .AsNoTracking()
                .Where(x => includeInactive || x.Active == 1)
                .OrderBy(x => x.RoleName)
                .ThenBy(x => x.RoleId)
                .ProjectTo<RoleTypeResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }

        public Task<RoleTypeResponseDto?> GetByIdAsync(int roleId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | RoleId: {RoleId}", roleId);

            return context.RoleTypes
                .AsNoTracking()
                .Where(x => x.RoleId == roleId)
                .ProjectTo<RoleTypeResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
