using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories
{
    public sealed class ProductionRepository(
        DapperContext dapperContext,
        ILogger<ProductionRepository> logger) : IProductionRepository
    {
        public async Task<PagedResponseDto<ProductionListResponseDto>> GetGridAsync(
            ProductionListRequestDto request,
            int actorUserId,
            string roleId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            logger.LogInformation(
                "STEP:[3] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | RoleId: {RoleId} | Page: {Page} | PageSize: {PageSize} | Database operation started",
                operationName, actorUserId, request.ClientId, roleId, page, pageSize);

            try
            {
                var parameters = new DynamicParameters();

                // Production Grid parameters
                parameters.Add("@ClientId", request.ClientId, DbType.Int32);
                parameters.Add("@ActorUserId", actorUserId, DbType.Int32);
                parameters.Add("@RoleId", roleId, DbType.String, size: 20);
                parameters.Add("@FromDate", request.FromDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
                parameters.Add("@ToDate", request.ToDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
                parameters.Add("@Process", request.Process?.Trim(), DbType.String, size: 250);
                parameters.Add("@SubProcess", request.SubProcess?.Trim(), DbType.String, size: 250);
                parameters.Add("@Status", request.Status?.Trim(), DbType.String, size: 100);
                parameters.Add("@Search", request.Search?.Trim(), DbType.String, size: 300);
                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);

                // Additional legacy search filters
                parameters.Add("@ReferenceId", request.ReferenceId, DbType.Int32);
                parameters.Add("@ProcessedBy", request.ProcessedBy?.Trim(), DbType.String, size: 50);
                parameters.Add("@QcDate", request.QcDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
                parameters.Add("@QcProcessedBy", request.QcProcessedBy?.Trim(), DbType.String, size: 50);
                parameters.Add("@Bdm", request.Bdm?.Trim(), DbType.String, size: 300);
                parameters.Add("@AgencyId", request.AgencyId, DbType.Int32);

                var storedProcedure =
                    StoredProcedureNames.Production.sp_Get_Production_Grid_Dig;

                logger.LogInformation(
                    "Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | StoredProcedure: {StoredProcedure} | ParameterCount: {ParameterCount}",
                    operationName,
                    actorUserId,
                    request.ClientId,
                    storedProcedure,
                    parameters.ParameterNames.Count());

                // Execute stored procedure through the shared DapperContext
                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    storedProcedure,
                    parameters,
                    cancellationToken);

                // Result 1: Production records
                var items = (await result.ReadAsync<ProductionListResponseDto>()).ToList();

                // Result 2: Total record count
                var totalCount = await result.ReadFirstAsync<int>();

                // Result 3: Dynamic grid columns
                var columns = (await result.ReadAsync<GridColumnDto>()).ToList();

                // Result 4: Dynamic grid actions
                var actionRows = (await result.ReadAsync<GridActionRow>()).ToList();

                var actions = actionRows.Select(action => new GridActionDto
                {
                    Label = action.Label,
                    Type = action.Type,
                    Method = action.Method,
                    Variant = action.Variant ?? "default",
                    Icon = action.Icon,
                    HideWhen = string.IsNullOrWhiteSpace(action.HideWhenField)
                        ? null
                        : new ActionHideWhenDto
                        {
                            Field = action.HideWhenField,
                            Value = action.HideWhenEquals switch
                            {
                                bool boolValue => boolValue,
                                byte byteValue => byteValue != 0,
                                short shortValue => shortValue != 0,
                                int intValue => intValue != 0,
                                _ => action.HideWhenEquals
                            }
                        }
                }).ToList();

                // Result 5: Dynamic grid filters
                var filterRows = (await result.ReadAsync<GridFilterRow>()).ToList();

                var filters = filterRows.Select(filter => new GridFilterDto
                {
                    Field = filter.Field,
                    Label = filter.Label,
                    InputType = filter.InputType,
                    Format = filter.Format,
                    DropdownFunction = filter.DropdownFunction,
                    IsRequired = filter.IsRequired,
                    DefaultValue = filter.DefaultValue
                }).ToList();

                logger.LogInformation(
                    "STEP:[4] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | Items: {ItemCount} | TotalCount: {TotalCount} | Columns: {ColumnCount} | Actions: {ActionCount} | Filters: {FilterCount} | Database operation completed",
                    operationName,
                    actorUserId,
                    request.ClientId,
                    items.Count,
                    totalCount,
                    columns.Count,
                    actions.Count,
                    filters.Count);

                return new PagedResponseDto<ProductionListResponseDto>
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
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(
                    "Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | Database operation cancelled",
                    operationName, actorUserId, request.ClientId);

                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | RoleId: {RoleId} | Failed to retrieve Production grid",
                    operationName, actorUserId, request.ClientId, roleId);

                throw;
            }
        }
    }
}
