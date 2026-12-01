using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Data;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Mappings;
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

                using var connection = dapperContext.CreateConnection();

                using var result = await connection.QueryMultipleAsync(
                    new CommandDefinition(
                        commandText: StoredProcedureNames.Clients.SP_GetClientGrid_Dig,
                        parameters: parameters,
                        commandType: CommandType.StoredProcedure,
                        commandTimeout: 30,
                        cancellationToken: cancellationToken));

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
                    Label = x.Label,
                    Type = x.Type,
                    Method = x.Method,
                    Variant = x.Variant ?? string.Empty,
                    Icon = x.Icon ?? string.Empty,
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
        public async Task AddClientSopAsync( ClientSop sop,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | AddClientSopAsync | Adding SOP entity.");

            await context.ClientSops.AddAsync(sop, cancellationToken);
        }
        public Task<ClientSop?> GetTrackedClientSopByIdAsync( int sopId, int clientId,int? activityId,bool activeOnly,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetTrackedClientSopByIdAsync | SopId: {SopId}, ClientId: {ClientId}, ActivityId: {ActivityId}, ActiveOnly: {ActiveOnly}",
                sopId, clientId, activityId, activeOnly);

            var query = context.ClientSops
                .Where(x => x.SopId == sopId && x.ClientId == clientId);

            if (activityId.HasValue)
            {
                query = query.Where(x => x.ActivityId == activityId);
            }

            if (activeOnly)
            {
                query = query.Where(x => x.Active == 1);
            }

            return query.FirstOrDefaultAsync(cancellationToken);
        }
        public Task<ClientSopResponseDto?> GetClientSopByIdAsync( int sopId,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientSopByIdAsync | SopId: {SopId}", sopId);

            return context.ClientSops
                .AsNoTracking()
                .Where(x => x.SopId == sopId)
                .ProjectTo<ClientSopResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public Task<List<ClientSopResponseDto>> GetClientSopsAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientSopsAsync | ClientId: {ClientId}, IncludeInactive: {IncludeInactive}",
                clientId, includeInactive);

            return context.ClientSops
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .Where(x => includeInactive || x.Active == 1)
                .OrderByDescending(x => x.CreatedDate)
                .ThenByDescending(x => x.SopId)
                .ProjectTo<ClientSopResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }

    }
}
