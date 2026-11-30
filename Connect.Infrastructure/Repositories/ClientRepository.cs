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
using System.Linq.Expressions;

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
                .Where(x => x.CompiledId == compiledId && x.ParentId == null)
                .ProjectTo<ClientProcessResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        //public Task<List<ClientProcessResponseDto>> GetClientCompiledByClientIdAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default)
        //{
        //    logger.LogInformation("STEP:[1] | GetClientCompiledByClientIdAsync | ClientId: {ClientId}, IncludeInactive: {IncludeInactive}", clientId, includeInactive);

        //    return context.ClientCompiledRecords
        //        .AsNoTracking()
        //        .Where(x => x.ClientId == clientId && x.ParentId == null)
        //        .Where(x => includeInactive || x.Active == 1)
        //        .OrderBy(x => x.Process)
        //        .ThenBy(x => x.CompiledId)
        //        .ProjectTo<ClientProcessResponseDto>(mapper.ConfigurationProvider)
        //        .ToListAsync(cancellationToken);
        //}
        public async Task<List<ClientProcessResponseDto>> GetClientCompiledByClientIdAsync( int clientId,bool includeInactive,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientCompiledByClientIdAsync | ClientId: {ClientId}, IncludeInactive: {IncludeInactive}",
                clientId, includeInactive);

            var query =
                from process in context.ClientCompiledRecords.AsNoTracking()

                join client in context.Clients.AsNoTracking()
                    on process.ClientId equals client.ClientId into clientJoin
                from client in clientJoin.DefaultIfEmpty()

                where process.ClientId == clientId
                      && process.ParentId == null
                      && (includeInactive || process.Active == 1)

                orderby process.Process, process.CompiledId

                select new ClientProcessResponseDto
                {
                    CompiledId = process.CompiledId,
                    ClientId = process.ClientId,
                    ClientName = client != null ? client.ClientName : null,
                    Process = process.Process,
                    Active = process.Active,
                    EffDate = process.EffDate,
                    Fte=process.Fte
                    
                };

            return await query.ToListAsync(cancellationToken);
        }
        public Task<ClientSubProcessResponseDto?> GetClientCompiledSubProcessByIdAsync(int compiledId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledSubProcessByIdAsync | CompiledId: {CompiledId}", compiledId);

            return context.ClientCompiledRecords
                .AsNoTracking()
                .Where(x => x.CompiledId == compiledId && x.ParentId != null)
                .ProjectTo<ClientSubProcessResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }

        //public Task<List<ClientSubProcessResponseDto>> GetClientCompiledSubProcessesAsync(int clientId, int? parentId, bool includeInactive, CancellationToken cancellationToken = default)
        //{
        //    logger.LogInformation("STEP:[1] | GetClientCompiledSubProcessesAsync | ClientId: {ClientId}, ParentId: {ParentId}, IncludeInactive: {IncludeInactive}",
        //        clientId, parentId, includeInactive);

        //    return context.ClientCompiledRecords
        //        .AsNoTracking()
        //        .Where(x => x.ClientId == clientId && x.ParentId != null)
        //        .Where(x => parentId == null || x.ParentId == parentId)
        //        .Where(x => includeInactive || x.Active == 1)
        //        .OrderBy(x => x.ParentId)
        //        .ThenBy(x => x.SubProcess)
        //        .ThenBy(x => x.CompiledId)
        //        .ProjectTo<ClientSubProcessResponseDto>(mapper.ConfigurationProvider)
        //        .ToListAsync(cancellationToken);
        //}

        public async Task<List<ClientSubProcessResponseDto>> GetClientCompiledSubProcessesAsync(int clientId, int? parentId, bool includeInactive,  CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientCompiledSubProcessesAsync | ClientId: {ClientId}, ParentId: {ParentId}, IncludeInactive: {IncludeInactive}",
                clientId, parentId, includeInactive);

            var query =
                from subProcess in context.ClientCompiledRecords.AsNoTracking()

                    // Client join
                join client in context.Clients.AsNoTracking()
                    on subProcess.ClientId equals client.ClientId into clientJoin
                from client in clientJoin.DefaultIfEmpty()

                    // Self join to get parent Process name
                join process in context.ClientCompiledRecords.AsNoTracking()
                    on subProcess.ParentId equals (int?)process.CompiledId into processJoin
                from process in processJoin.DefaultIfEmpty()

                where subProcess.ClientId == clientId
                      && subProcess.ParentId != null
                      && (parentId == null || subProcess.ParentId == parentId)
                      && (includeInactive || subProcess.Active == 1)

                orderby subProcess.ParentId,
                        subProcess.SubProcess,
                        subProcess.CompiledId

                select new ClientSubProcessResponseDto
                {
                    CompiledId = subProcess.CompiledId,
                    ClientId = subProcess.ClientId,
                    ClientName = client != null ? client.ClientName : null,

                    ParentId = subProcess.ParentId,

                    Process = process != null ? process.Process : null,
                    SubProcess = subProcess.SubProcess,

                    Active = subProcess.Active,
                    EffDate = subProcess.EffDate,

                    SubprocessCreatedBy = subProcess.SubprocessCreatedBy,
                    SubprocessCreatedDate = subProcess.SubprocessCreatedDate,
                    SubprocessUpdatedBy = subProcess.SubprocessUpdatedBy,
                    SubprocessUpdatedDate = subProcess.SubprocessUpdatedDate
                };

            return await query.ToListAsync(cancellationToken);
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
                .Where(x => x.Aid == aid)
                .ProjectTo<ClientActivityResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }
        //public Task<List<ClientActivityResponseDto>> GetClientActivitiesAsync(int clientId, int? processId, int? subProcessId, bool includeInactive, CancellationToken cancellationToken = default)
        //{
        //    logger.LogInformation("STEP:[1] | GetClientActivitiesAsync | ClientId: {ClientId}, ProcessId: {ProcessId}, SubProcessId: {SubProcessId}, IncludeInactive: {IncludeInactive}",
        //        clientId, processId, subProcessId, includeInactive);

        //    return context.Activities
        //        .AsNoTracking()
        //        .Where(x => x.ClientId == clientId)
        //        .Where(x => processId == null || x.ProcessId == processId)
        //        .Where(x => subProcessId == null || x.SubProcessId == subProcessId)
        //        .Where(x => includeInactive || x.Active == 1)
        //        .OrderBy(x => x.ProcessId)
        //        .ThenBy(x => x.SubProcessId)
        //        .ThenBy(x => x.ActivityName)
        //        .ThenBy(x => x.Aid)
        //        .ProjectTo<ClientActivityResponseDto>(mapper.ConfigurationProvider)
        //        .ToListAsync(cancellationToken);
        //}
        public async Task<List<ClientActivityResponseDto>> GetClientActivitiesAsync( int clientId, int? processId, int? subProcessId, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientActivitiesAsync | ClientId: {ClientId}, ProcessId: {ProcessId}, SubProcessId: {SubProcessId}, IncludeInactive: {IncludeInactive}",
                clientId, processId, subProcessId, includeInactive);

            var query =
                from activity in context.Activities.AsNoTracking()

                    // Client join
                join client in context.Clients.AsNoTracking()
                    on activity.ClientId equals client.ClientId into clientJoin
                from client in clientJoin.DefaultIfEmpty()

                    // Process join
                join process in context.ClientCompiledRecords.AsNoTracking()
                    on activity.ProcessId equals (int?)process.CompiledId into processJoin
                from process in processJoin.DefaultIfEmpty()

                    // SubProcess join
                join subProcess in context.ClientCompiledRecords.AsNoTracking()
                    on activity.SubProcessId equals (int?)subProcess.CompiledId into subProcessJoin
                from subProcess in subProcessJoin.DefaultIfEmpty()

                where activity.ClientId == clientId
                      && (processId == null || activity.ProcessId == processId)
                      && (subProcessId == null || activity.SubProcessId == subProcessId)
                      && (includeInactive || activity.Active == 1)

                orderby activity.ProcessId,
                        activity.SubProcessId,
                        activity.ActivityName,
                        activity.Aid

                select new ClientActivityResponseDto
                {
                    Aid = activity.Aid,

                    ClientId = activity.ClientId,
                    ClientName = client != null ? client.ClientName : null,

                    ProcessId = activity.ProcessId,
                    ProcessName = process != null ? process.Process : null,

                    SubProcessId = activity.SubProcessId,
                    SubProcessName = subProcess != null
                        ? subProcess.SubProcess
                        : null,

                    ActivityId = activity.ActivityId,
                    ActivityName = activity.ActivityName,

                    Active = activity.Active,
                    Frequency = activity.Frequency,
                    Description = activity.Description,
                    EffDate = activity.EffDate,
                    SlaTat = activity.SlaTat,
                    SlaAccuracy = activity.SlaAccuracy,
                    IsStdTime = activity.IsStdTime,
                    StdTime = activity.StdTime,
                    Fte = activity.Fte,
                    BulkTime = activity.BulkTime,
                    AuditBilling = activity.AuditBilling,
                    ClientSpocOne = activity.ClientSpocOne,
                    ClientSpocTwo = activity.ClientSpocTwo,
                    ClientSpocThree = activity.ClientSpocThree,
                    TermDate = activity.TermDate,
                    AddedById = activity.AddedById,
                    AddedDate = activity.AddedDate,
                    UpdatedById = activity.UpdatedById,
                    UpdatedDate = activity.UpdatedDate
                };

            return await query.ToListAsync(cancellationToken);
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
                .Where(x => x.SowId == sowId)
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
                .Where(x => x.MsaId == msaId)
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
                .Where(x => x.OdsId == odsId)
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
