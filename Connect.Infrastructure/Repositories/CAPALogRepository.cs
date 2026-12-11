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
    public class CAPALogRepository(ConnectDBContext context, ILogger<CAPALogRepository> logger, IMapper mapper , DapperContext dapperContext) : ICAPALogRepository
    {
        public async Task<PagedResponseDto<CAPALogResponseDto>> GetGridAsync(int loggedInUserId, string roleId, int month,int year, int page,int pageSize, string? search,  string? sortBy, string? sortDirection,long? capaId,long? referenceId,string? status, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetGridAsync | Fetching CAPA grid. UserId: {UserId}, RoleId: {RoleId}, Month: {Month}, Year: {Year}, Page: {Page}, PageSize: {PageSize}",
                loggedInUserId, roleId, month, year, page, pageSize);

            try
            {
                var parameters = new DynamicParameters();

                parameters.Add("@LoggedInUserId", loggedInUserId, DbType.Int32);
                parameters.Add("@RoleId", roleId, DbType.String);
                parameters.Add("@Month", month, DbType.Int32);
                parameters.Add("@Year", year, DbType.Int32);
                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);
                parameters.Add("@Search", search, DbType.String);
                parameters.Add("@SortBy", sortBy, DbType.String);
                parameters.Add("@SortDirection", sortDirection, DbType.String);
                parameters.Add("@CAPAID", capaId, DbType.Int64);
                parameters.Add("@ReferenceID", referenceId, DbType.Int64);
                parameters.Add("@Status", status, DbType.String);

                logger.LogInformation(
                    "STEP:[2] | GetGridAsync | Executing stored procedure. StoredProcedure: {StoredProcedure}",
                    StoredProcedureNames.CAPA.SP_GetCAPALogGrid_Dig);             

                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(StoredProcedureNames.CAPA.SP_GetCAPALogGrid_Dig, parameters, cancellationToken);

                // Result 1: CAPA records
                var items = (await result.ReadAsync<CAPALogResponseDto>())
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
                    "STEP:[3] | GetGridAsync | Result sets read. Items: {ItemCount}, TotalCount: {TotalCount}, Columns: {ColumnCount}, Actions: {ActionCount}, Filters: {FilterCount}",
                    items.Count, totalCount, columns.Count, actions.Count, filters.Count);

                return new PagedResponseDto<CAPALogResponseDto>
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
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "GetGridAsync | Error fetching CAPA grid data.");

                throw;
            }
        }
        public async Task AddAsync(CAPALog entity, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | AddAsync | Adding CAPA entity.");

            await context.CAPALogs.AddAsync(entity, cancellationToken);
        }
        public Task<CAPALog?> GetTrackedByIdAsync(long capaId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetTrackedByIdAsync | CAPAID: {CAPAID}",
                capaId);

            return context.CAPALogs.FirstOrDefaultAsync(
                x => x.CAPAID == capaId && x.Active == true,
                cancellationToken);
        }
        public Task<CAPALogResponseDto?> GetByIdAsync(long capaId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetByIdAsync | CAPAID: {CAPAID}",
                capaId);

            return context.CAPALogs
                .AsNoTracking()
                .Where(x => x.CAPAID == capaId && x.Active == true)
                .ProjectTo<CAPALogResponseDto>(
                    mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<bool> DeleteAsync(long capaId, int userId, string Username, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | DeleteAsync | CAPAID: {CAPAID}, UserId: {UserId}",
                capaId, userId);

            var entity = await GetTrackedByIdAsync(capaId, cancellationToken);
            if (entity is null)
            {
                logger.LogWarning(
                    "STEP:[2] | DeleteAsync | CAPA not found or already inactive. CAPAID: {CAPAID}",
                    capaId);

                return false;
            }

            entity.Active = false;
            entity.ModifiedBy = userId;
            entity.ModifiedByName = Username;
            entity.DeletedBy = userId;
            entity.DeletedByName = Username;
            entity.DeletedDate = DateTime.Now;
            entity.ModifiedDate = DateTime.Now;

            logger.LogInformation(
                "STEP:[2] | DeleteAsync | CAPA marked inactive (pending save). CAPAID: {CAPAID}",
                capaId);

            return true;
        }
      
    }

   
}
