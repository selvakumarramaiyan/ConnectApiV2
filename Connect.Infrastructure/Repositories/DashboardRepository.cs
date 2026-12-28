using AutoMapper;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories
{
    public class DashboardRepository(DapperContext dapperContext, IMapper mapper, 
        ILogger<DashboardRepository> logger) : IDashboardRepository
    {
        public async Task<PagedResponseDto<HoursAvailabilityResponseDto>> GetGridAsync(int clientId, int year,
            int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[6] | GetGridAsync | Fetching hours availability grid. " +
                "ClientId: {ClientId}, Year: {Year}, Page: {Page}, PageSize: {PageSize}, Active: {Active}",
                clientId, year, page, pageSize, active);

            try
            {
                var parameters = new DynamicParameters();

                parameters.Add("@ClientId", clientId, DbType.Int32);
                parameters.Add("@Year", year, DbType.Int32);
                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);
                parameters.Add("@Search", search, DbType.String, size: 300);
                parameters.Add("@SortBy",
                    string.IsNullOrWhiteSpace(sortBy) ? "MonthId" : sortBy.Trim(),
                    DbType.AnsiString, size: 50);

                parameters.Add("@SortDirection",
                    string.IsNullOrWhiteSpace(sortDirection) ? "asc" : sortDirection.Trim(),
                    DbType.AnsiString, size: 10);

                parameters.Add("@Active", active ?? false, DbType.Boolean);

                logger.LogInformation("STEP:[7] | GetGridAsync | Executing stored procedure. " +
                    "StoredProcedure: {StoredProcedure}", StoredProcedureNames.Dashboard.sp_Get_Hours_Availability_Dig);

                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.Dashboard.sp_Get_Hours_Availability_Dig,
                    parameters, cancellationToken);

                // Result 1: Hours availability records
                var hoursAvailabilityDtos = (await result.ReadAsync<HoursAvailabilityResponseDto>()).ToList();

                // Result 2: Total count
                var totalCount = await result.ReadSingleAsync<int>();

                // Result 3: Grid columns
                var columns = (await result.ReadAsync<GridColumnDto>()).ToList();

                // Result 4: Grid actions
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

                logger.LogInformation("STEP:[8] | GetGridAsync | Result sets read successfully. " +
                    "HoursAvailability: {RecordCount}, TotalCount: {TotalCount}, " +
                    "Columns: {ColumnCount}, Actions: {ActionCount}, Filters: {FilterCount}",
                    hoursAvailabilityDtos.Count, totalCount, columns.Count, actions.Count, filters.Count);

                return new PagedResponseDto<HoursAvailabilityResponseDto>
                {
                    Items = hoursAvailabilityDtos,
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
                logger.LogError(ex, "STEP:[9] | GetGridAsync | Error fetching hours availability grid data. " +
                    "ClientId: {ClientId}, Year: {Year}", clientId, year);
                throw;
            }
        }
            public async Task<RequiredFteResponseDto?> GetRequiredFteAsync(int clientId,int year,CancellationToken cancellationToken = default)
            {
                logger.LogInformation(
                    "STEP:[6] | GetRequiredFteAsync | Fetching required FTE. " +
                    "ClientId: {ClientId}, Year: {Year}",
                    clientId, year);

                try
                {
                    var parameters = new DynamicParameters();

                    parameters.Add("@ClientID", clientId, DbType.Int32);
                    parameters.Add("@Year", year, DbType.Int32);

                    logger.LogInformation(
                        "STEP:[7] | GetRequiredFteAsync | Executing stored procedure. " +
                        "StoredProcedure: {StoredProcedure}",
                        StoredProcedureNames.Dashboard.sp_GetRequiredFTE_Dig);

                    var response =
                        await dapperContext.ExecuteStoredProcedureSingleAsync<RequiredFteResponseDto>(
                            StoredProcedureNames.Dashboard.sp_GetRequiredFTE_Dig,
                            parameters,
                            cancellationToken);

                    logger.LogInformation(
                        "STEP:[8] | GetRequiredFteAsync | Required FTE retrieved. " +
                        "ClientId: {ClientId}, Year: {Year}, HasData: {HasData}",
                        clientId, year, response is not null);

                    return response;
                }
                catch (OperationCanceledException)
                    when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "STEP:[9] | GetRequiredFteAsync | Error fetching required FTE. " +
                        "ClientId: {ClientId}, Year: {Year}",
                        clientId, year);

                    throw;
                }
            }
    }

   
}
