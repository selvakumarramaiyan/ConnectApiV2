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
    public sealed class ClientRepository(ConnectDBContext context, ILogger<ClientRepository> logger, IMapper mapper , DapperContext dapperContext) : IClientRepository
    {
        public async Task AddAsync(Client client, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Adding client entity.");

            await context.Clients.AddAsync(client, cancellationToken);
        }
        public Task<Client?> GetTrackedByIdAsync(int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedByIdAsync | ClientId: {ClientId}",
                clientId);

            return context.Clients.FirstOrDefaultAsync(x => x.ClientId == clientId, cancellationToken);
        }
        public Task<ClientDemographicsResponseDto?> GetByIdAsync(int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | ClientId: {ClientId}", clientId);

            return context.Clients
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .ProjectTo<ClientDemographicsResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }      
        public Task<string?> GetClientNameAsync(int clientId, CancellationToken cancellationToken = default)
        {
            return context.Clients
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .Select(x => x.ClientName)
                .FirstOrDefaultAsync(cancellationToken);
        }      
        public async Task<PagedResponseDto<ClientDemographicsResponseDto>> GetGridAsync(int page, int pageSize, string? search, string? sortBy, string? sortDirection, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
        "STEP:[1] | GetGridAsync | Fetching client demographics grid. Page: {Page}, PageSize: {PageSize}",
        page, pageSize);

            try
            {
                var parameters = new DynamicParameters();

                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);
                parameters.Add("@Search", search, DbType.String);
                parameters.Add("@SortBy", sortBy, DbType.String);
                parameters.Add("@SortDirection", sortDirection, DbType.String);

                // Map Contact_First_Name to ContactFirstName, if applicable.
                DefaultTypeMap.MatchNamesWithUnderscores = true;

                logger.LogInformation(
                    "STEP:[2] | GetGridAsync | Executing stored procedure. StoredProcedure: {StoredProcedure}",
                    StoredProcedureNames.Clients.SP_GetClientGrid_Dig);

               
                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(StoredProcedureNames.Clients.SP_GetClientGrid_Dig, parameters, cancellationToken);


                // Result 1: Client records
                var items = (await result.ReadAsync<ClientDemographicsResponseDto>())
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

                return new PagedResponseDto<ClientDemographicsResponseDto>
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
                    "GetGridAsync | Error fetching client demographics grid data.");

                throw;
            }
        }
        public async Task<List<ClientDropdownResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await context.Clients
                .AsNoTracking()
                .Where(x => x.Active == 1)
                .OrderBy(x => x.ClientName)
                .Select(x => new ClientDropdownResponseDto
                {
                    ClientId = x.ClientId,
                    ClientName = x.ClientName
                })
                .ToListAsync(cancellationToken);
        }
        public async Task<ClientHierarchyDeleteResponseDto?> DeleteClientHierarchyAsync(int Id, int userId, string type, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | DeleteClientHierarchyAsync | Executing client hierarchy deletion. Id: {Id}",
                Id);

            var parameters = new DynamicParameters();

            parameters.Add("@DeleteType", type, DbType.String, size: 20);
            parameters.Add("@Id", Id, DbType.Int32);
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@TermDate", null, DbType.DateTime);

            var result = await dapperContext.ExecuteStoredProcedureSingleAsync<ClientHierarchyDeleteResponseDto>(
                StoredProcedureNames.Clients.SP_DeleteClientHierarchy_Dig,
                parameters,
                cancellationToken);

            logger.LogInformation(
                "STEP:[2] | DeleteClientHierarchyAsync | Stored procedure execution completed. Id: {Id}, Success: {Success}",
                Id,
                result?.Success);

            return result;
        }

    }
}
