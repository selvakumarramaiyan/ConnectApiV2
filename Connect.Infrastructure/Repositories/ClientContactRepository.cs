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
    public class ClientContactRepository(ConnectDBContext context, ILogger<ClientContactRepository> logger, IMapper mapper,DapperContext dapperContext) : IClientContactRepository
    {
        public async Task ClientContactAddAsync(ClientContact contact, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Adding client contact entity.");

            await context.ClientContacts.AddAsync(contact, cancellationToken);
        }
        public Task<ClientContact?> GetTrackedClientContactActiveAsync(int ccid, int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedActiveAsync | Ccid: {Ccid}, ClientId: {ClientId}", ccid, clientId);

            return context.ClientContacts
                .FirstOrDefaultAsync(x => x.Ccid == ccid && x.ClientId == clientId && x.Active == 1, cancellationToken);
        }
        public Task<ClientContactResponseDto?> GetClientContactByIdAsync(int ccid, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Ccid: {Ccid}", ccid);

            return context.ClientContacts
                .AsNoTracking()
                .Where(x => x.Ccid == ccid)
                .ProjectTo<ClientContactResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public Task<List<ClientContactResponseDto>> GetClientContactByClientIdAsync(int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientContactByClientIdAsync | ClientId: {ClientId}", clientId);

            return context.ClientContacts
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && x.Active == 1)
                .OrderBy(x => x.ContactName)
                .ProjectTo<ClientContactResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
        public async Task<PagedResponseDto<ClientContactResponseDto>> GetGridAsync(int clientId,int page,int pageSize,string? search,string? sortBy,string? sortDirection,bool? active ,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetGridAsync | Fetching client contacts grid. ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
                clientId, page, pageSize);

            try
            {
                var parameters = new DynamicParameters();

                parameters.Add("@ClientId", clientId, DbType.Int32);
                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);
                parameters.Add("@Search", search, DbType.String);
                parameters.Add("@SortBy", sortBy, DbType.String);
                parameters.Add("@SortDirection", sortDirection, DbType.String);
                parameters.Add(
                  "@Active",
                  active == true ? true : (object)DBNull.Value,
                  DbType.Boolean);


                DefaultTypeMap.MatchNamesWithUnderscores = true;

                logger.LogInformation(
                    "STEP:[2] | GetGridAsync | Executing stored procedure. StoredProcedure: {StoredProcedure}",
                    StoredProcedureNames.ClientContacts.SP_GetClientContactGrid_Dig);

                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.ClientContacts.SP_GetClientContactGrid_Dig,
                    parameters,
                    cancellationToken);

                // Result 1: Contact records
                var items = (await result.ReadAsync<ClientContactResponseDto>())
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

                return new PagedResponseDto<ClientContactResponseDto>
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
                    "GetGridAsync | Error fetching client contacts grid. ClientId: {ClientId}",
                    clientId);

                throw;
            }
        }

        public Task<List<ClientContactDropdownResponseDto>> GetClientContactDropdownAsync(int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientContactDropdownAsync | ClientId: {ClientId}",
                clientId);

            return context.ClientContacts
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && x.Active == 1)
                .OrderBy(x => x.ContactName)
                .ThenBy(x => x.Ccid)
                .ProjectTo<ClientContactDropdownResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
