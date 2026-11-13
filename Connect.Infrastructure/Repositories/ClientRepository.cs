using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Mappings;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Linq.Expressions;

namespace Connect.Infrastructure.Repositories
{
    public sealed class ClientRepository(ConnectDBContext context, ILogger<ClientRepository> logger , IMapper mapper) : IClientRepository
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
                .Where(x => x.Ccid == ccid && x.Active == 1)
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

        // ---------------------------------------------------------------------
        public async Task<(List<ClientDemographicsResponseDto> Items, int TotalCount)> GetAllAsync(
            int page, int pageSize, string? search, string? sortBy, string? sortDirection,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetAllAsync | Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                page, pageSize, search, sortBy, sortDirection);

            var query = context.Clients.AsNoTracking();

            // 1. Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(c =>
                    (c.ClientName != null && c.ClientName.Contains(term)) ||
                    (c.Industry != null && c.Industry.Contains(term)) ||
                    (c.City != null && c.City.Contains(term)) ||
                    (c.State != null && c.State.Contains(term)) ||
                    (c.Zip != null && c.Zip.Contains(term)) ||
                    (c.PhoneNo != null && c.PhoneNo.Contains(term)) ||
                    (c.TypeOfClient != null && c.TypeOfClient.Contains(term)));
            }

            // Count filtered records before paging.
            var totalCount = await query.CountAsync(cancellationToken);

            // 2. Sorting
            var descending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<Client> ordered = sortBy?.Trim().ToLowerInvariant() switch
            {
                "clientname" or "name" => ApplyOrder(query, c => c.ClientName, descending),
                "industry" => ApplyOrder(query, c => c.Industry, descending),
                "city" => ApplyOrder(query, c => c.City, descending),
                "state" => ApplyOrder(query, c => c.State, descending),
                "typeofclient" => ApplyOrder(query, c => c.TypeOfClient, descending),
                "startdate" => ApplyOrder(query, c => c.StartDate, descending),
                "enddate" => ApplyOrder(query, c => c.EndDate, descending),
                "active" => ApplyOrder(query, c => c.Active, descending),
                "createddate" => ApplyOrder(query, c => c.Createddate, descending),
                _ => query.OrderBy(c => c.ClientId)
            };

            // Stable ordering for pagination.
            ordered = ordered.ThenBy(c => c.ClientId);

            // 3. Pagination + projection
            var items = await ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<ClientDemographicsResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task AddClientCompiledAsync(ClientCompiled compiled, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddClientCompiledAsync | Adding client compiled entity.");

            await context.ClientCompiledRecords.AddAsync(compiled, cancellationToken);
        }

        public async Task<int> GetNextClientCompiledPsidAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetNextClientCompiledPsidAsync | Calculating next PSID.");

            var max = await context.ClientCompiledRecords.MaxAsync(x => x.Psid, cancellationToken);

            return (max ?? 0) + 1;
        }

        public Task<ClientCompiled?> GetTrackedClientCompiledByIdAsync(int compiledId, int clientId, bool activeOnly, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedClientCompiledByIdAsync | CompiledId: {CompiledId}, ClientId: {ClientId}, ActiveOnly: {ActiveOnly}",
                compiledId, clientId, activeOnly);

            return context.ClientCompiledRecords
                .Where(x => x.CompiledId == compiledId && x.ClientId == clientId)
                .Where(x => !activeOnly || x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<ClientProcessResponseDto?> GetClientCompiledByIdAsync(int compiledId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledByIdAsync | CompiledId: {CompiledId}", compiledId);

            return context.ClientCompiledRecords
                .AsNoTracking()
                .Where(x => x.CompiledId == compiledId && x.ParentId == null && x.Active == 1)
                .ProjectTo<ClientProcessResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<ClientProcessResponseDto>> GetClientCompiledByClientIdAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledByClientIdAsync | ClientId: {ClientId}, IncludeInactive: {IncludeInactive}", clientId, includeInactive);

            return context.ClientCompiledRecords
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && x.ParentId == null)
                .Where(x => includeInactive || x.Active == 1)
                .OrderBy(x => x.Process)
                .ThenBy(x => x.CompiledId)
                .ProjectTo<ClientProcessResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }

       
        public Task<ClientSubProcessResponseDto?> GetClientCompiledSubProcessByIdAsync(int compiledId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledSubProcessByIdAsync | CompiledId: {CompiledId}", compiledId);

            return context.ClientCompiledRecords
                .AsNoTracking()
                .Where(x => x.CompiledId == compiledId && x.ParentId != null && x.Active == 1)
                .ProjectTo<ClientSubProcessResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<ClientSubProcessResponseDto>> GetClientCompiledSubProcessesAsync(int clientId, int? parentId, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledSubProcessesAsync | ClientId: {ClientId}, ParentId: {ParentId}, IncludeInactive: {IncludeInactive}",
                clientId, parentId, includeInactive);

            return context.ClientCompiledRecords
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && x.ParentId != null)
                .Where(x => parentId == null || x.ParentId == parentId)
                .Where(x => includeInactive || x.Active == 1)
                .OrderBy(x => x.ParentId)
                .ThenBy(x => x.SubProcess)
                .ThenBy(x => x.CompiledId)
                .ProjectTo<ClientSubProcessResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }


        public async Task AddClientActivityAsync(ActivityMaster activity, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddClientActivityAsync | Adding activity entity.");

            await context.Activities.AddAsync(activity, cancellationToken);
        }

        public Task<ActivityMaster?> GetTrackedClientActivityByIdAsync(int aid, int clientId, bool activeOnly, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedClientActivityByIdAsync | Aid: {Aid}, ClientId: {ClientId}, ActiveOnly: {ActiveOnly}",
                aid, clientId, activeOnly);

            return context.Activities
                .Where(x => x.Aid == aid && x.ClientId == clientId)
                .Where(x => !activeOnly || x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<ClientActivityResponseDto?> GetClientActivityByIdAsync(int aid, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientActivityByIdAsync | Aid: {Aid}", aid);

            return context.Activities
                .AsNoTracking()
                .Where(x => x.Aid == aid && x.Active == 1)
                .ProjectTo<ClientActivityResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<ClientActivityResponseDto>> GetClientActivitiesAsync(int clientId, int? processId, int? subProcessId, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientActivitiesAsync | ClientId: {ClientId}, ProcessId: {ProcessId}, SubProcessId: {SubProcessId}, IncludeInactive: {IncludeInactive}",
                clientId, processId, subProcessId, includeInactive);

            return context.Activities
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .Where(x => processId == null || x.ProcessId == processId)
                .Where(x => subProcessId == null || x.SubProcessId == subProcessId)
                .Where(x => includeInactive || x.Active == 1)
                .OrderBy(x => x.ProcessId)
                .ThenBy(x => x.SubProcessId)
                .ThenBy(x => x.ActivityName)
                .ThenBy(x => x.Aid)
                .ProjectTo<ClientActivityResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }

        public async Task AddClientSowAsync(ClientSow sow, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddClientSowAsync | Adding SOW entity.");

            await context.ClientSows.AddAsync(sow, cancellationToken);
        }

        public Task<ClientSow?> GetTrackedClientSowByIdAsync(int sowId, int clientId, bool activeOnly, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedClientSowByIdAsync | SowId: {SowId}, ClientId: {ClientId}, ActiveOnly: {ActiveOnly}",
                sowId, clientId, activeOnly);

            return context.ClientSows
                .Where(x => x.SowId == sowId && x.ClientId == clientId)
                .Where(x => !activeOnly || x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<ClientSowResponseDto?> GetClientSowByIdAsync(int sowId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientSowByIdAsync | SowId: {SowId}", sowId);

            return context.ClientSows
                .AsNoTracking()
                .Where(x => x.SowId == sowId && x.Active == 1)
                .ProjectTo<ClientSowResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<ClientSowResponseDto>> GetClientSowsAsync(int clientId, int? processId, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientSowsAsync | ClientId: {ClientId}, ProcessId: {ProcessId}, IncludeInactive: {IncludeInactive}",
                clientId, processId, includeInactive);

            return context.ClientSows
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .Where(x => processId == null || x.ProcessId == processId)
                .Where(x => includeInactive || x.Active == 1)
                .OrderByDescending(x => x.CreatedDate)
                .ThenByDescending(x => x.SowId)
                .ProjectTo<ClientSowResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }

        public Task<string?> GetClientNameAsync(int clientId, CancellationToken cancellationToken = default)
        {
            return context.Clients
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .Select(x => x.ClientName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<string?> GetClientCompiledProcessNameAsync(int compiledId, int clientId, CancellationToken cancellationToken = default)
        {
            return context.ClientCompiledRecords
                .AsNoTracking()
                .Where(x => x.CompiledId == compiledId && x.ClientId == clientId && x.ParentId == null && x.Active == 1)
                .Select(x => x.Process)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task AddClientMsaAsync(ClientMsa msa, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddClientMsaAsync | Adding MSA entity.");

            await context.ClientMsas.AddAsync(msa, cancellationToken);
        }

        public Task<ClientMsa?> GetTrackedClientMsaByIdAsync(int msaId, int clientId, bool activeOnly, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedClientMsaByIdAsync | MsaId: {MsaId}, ClientId: {ClientId}, ActiveOnly: {ActiveOnly}",
                msaId, clientId, activeOnly);

            return context.ClientMsas
                .Where(x => x.MsaId == msaId && x.ClientId == clientId)
                .Where(x => !activeOnly || x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<ClientMsaResponseDto?> GetClientMsaByIdAsync(int msaId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientMsaByIdAsync | MsaId: {MsaId}", msaId);

            return context.ClientMsas
                .AsNoTracking()
                .Where(x => x.MsaId == msaId && x.Active == 1)
                .ProjectTo<ClientMsaResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<ClientMsaResponseDto>> GetClientMsasAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientMsasAsync | ClientId: {ClientId}, IncludeInactive: {IncludeInactive}", clientId, includeInactive);

            return context.ClientMsas
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .Where(x => includeInactive || x.Active == 1)
                .OrderByDescending(x => x.CreatedDate)
                .ThenByDescending(x => x.MsaId)
                .ProjectTo<ClientMsaResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }


        public async Task AddClientOtherDocAsync(ClientOtherDoc doc, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddClientOtherDocAsync | Adding other document entity.");

            await context.ClientOtherDocs.AddAsync(doc, cancellationToken);
        }

        public Task<ClientOtherDoc?> GetTrackedClientOtherDocByIdAsync(int odsId, int clientId, bool activeOnly, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedClientOtherDocByIdAsync | OdsId: {OdsId}, ClientId: {ClientId}, ActiveOnly: {ActiveOnly}",
                odsId, clientId, activeOnly);

            return context.ClientOtherDocs
                .Where(x => x.OdsId == odsId && x.ClientId == clientId)
                .Where(x => !activeOnly || x.Active == 1)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<ClientOtherDocResponseDto?> GetClientOtherDocByIdAsync(int odsId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientOtherDocByIdAsync | OdsId: {OdsId}", odsId);

            return context.ClientOtherDocs
                .AsNoTracking()
                .Where(x => x.OdsId == odsId && x.Active == 1)
                .ProjectTo<ClientOtherDocResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public Task<List<ClientOtherDocResponseDto>> GetClientOtherDocsAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientOtherDocsAsync | ClientId: {ClientId}, IncludeInactive: {IncludeInactive}", clientId, includeInactive);

            return context.ClientOtherDocs
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .Where(x => includeInactive || x.Active == 1)
                .OrderByDescending(x => x.CreatedDate)
                .ThenByDescending(x => x.OdsId)
                .ProjectTo<ClientOtherDocResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }



        public async Task<PagedResponseDto<ClientDemographicsResponseDto>> GetGridAsync(
            int page,
            int pageSize,
            string? search,
            string? sortBy,
            string? sortDirection,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "Fetching demo grid. Page: {Page}, PageSize: {PageSize}",
                page, pageSize);

            var connection = context.Database.GetDbConnection();
            var closeConnection = connection.State != ConnectionState.Open;

            try
            {
                if (closeConnection)
                    await connection.OpenAsync(cancellationToken);

                // Map Contact_First_Name to ContactFirstName, if applicable.
                DefaultTypeMap.MatchNamesWithUnderscores = true;

                using var result = await connection.QueryMultipleAsync(
                    new CommandDefinition(
                        "[Conn].[SP_GetClientGrid_Dig]",
                        new
                        {
                            Page = page,
                            PageSize = pageSize,
                            Search = search,
                            SortBy = sortBy,
                            SortDirection = sortDirection
                        },
                        commandType: CommandType.StoredProcedure,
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
                    Variant = x.Variant,
                    HideWhen = string.IsNullOrWhiteSpace(x.HideWhenField)
                        ? null
                        : new ActionHideWhenDto
                        {
                            Field = x.HideWhenField,
                            Value =  x.HideWhenEquals
                        }
                }).ToList();

                return new PagedResponseDto<ClientDemographicsResponseDto>
                {
                    Items = items,
                    Columns = columns,
                    Actions = actions,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                 
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching demo grid data.");
                throw;
            }
            finally
            {
                if (closeConnection && connection.State == ConnectionState.Open)
                    await connection.CloseAsync();
            }
        }

        private sealed class GridActionRow
        {
            public string Label { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;
            public string Method { get; set; } = string.Empty;
            public string? Variant { get; set; }
            public string? HideWhenField { get; set; }
            public object? HideWhenEquals { get; set; }
        }

     


        private static IOrderedQueryable<Client> ApplyOrder<TKey>(
            IQueryable<Client> query, Expression<Func<Client, TKey>> keySelector, bool descending)
            => descending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);


    }
}
