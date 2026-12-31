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
    public class ClientActivityRepository(ConnectDBContext context, ILogger<ClientActivityRepository> logger, IMapper mapper ,DapperContext dapperContext) : IClientActivityRepository
    {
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
        public async Task<List<ClientActivityResponseDto>> GetClientActivitiesAsync(int clientId, int? processId, int? subProcessId,
            bool includeInactive, CancellationToken cancellationToken = default)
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

                    // Client SPOC join
                join contact in context.ClientContacts.AsNoTracking()
                    on new
                    {
                        ContactId = activity.ClientSpoc,
                        ClientId = activity.ClientId
                    }
                    equals new
                    {
                        ContactId = (int?)contact.Ccid,
                        ClientId = (int?)contact.ClientId
                    } into contactJoin
                from contact in contactJoin.DefaultIfEmpty()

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
                    SubProcessName = subProcess != null ? subProcess.SubProcess : null,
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
                    ClientSpoc = activity.ClientSpoc,
                    ClientSpocName = contact != null ? contact.ContactName : null,
                    TermDate = activity.TermDate,
                    AddedById = activity.AddedById,
                    AddedDate = activity.AddedDate,
                    UpdatedById = activity.UpdatedById,
                    UpdatedDate = activity.UpdatedDate
                };

            return await query.ToListAsync(cancellationToken);
        }
        public Task<bool> IsDuplicateActivityAsync( int clientId,int? processId,int? subProcessId, string activityName,int excludeAid = 0,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | IsDuplicateActivityAsync | ClientId: {ClientId}, ProcessId: {ProcessId}, SubProcessId: {SubProcessId}, ExcludeAid: {ExcludeAid}",
                clientId, processId, subProcessId, excludeAid);

            string normalizedName = activityName.Trim();

            return context.Activities
                .AsNoTracking()
                .AnyAsync(x =>
                    x.ClientId == clientId &&
                    x.ProcessId == processId &&
                    x.SubProcessId == subProcessId &&
                    x.Active == 1 &&
                    x.Aid != excludeAid &&
                    x.ActivityName != null &&
                    x.ActivityName.Trim() == normalizedName,
                    cancellationToken);
        }
        public async Task<PagedResponseDto<ClientActivityResponseDto>> GetActivityGridAsync(int clientId, int? processId, int? subProcessId, int page, int pageSize,string? search, string? sortBy, string? sortDirection, bool? active,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetActivityGridAsync | ClientId: {ClientId}, ProcessId: {ProcessId}, SubProcessId: {SubProcessId}, Page: {Page}, PageSize: {PageSize}",
                clientId, processId, subProcessId, page, pageSize);

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ClientId", clientId, DbType.Int32);
                parameters.Add("@ProcessId", processId, DbType.Int32);
                parameters.Add("@SubProcessId", subProcessId, DbType.Int32);
                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);
                parameters.Add("@Search", search, DbType.String);
                parameters.Add("@SortBy", sortBy, DbType.String);
                parameters.Add("@SortDirection", sortDirection, DbType.String);
                parameters.Add("@Active", active == true ? 1 : (int?)null, DbType.Int32);

                DefaultTypeMap.MatchNamesWithUnderscores = true;

                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.Activities.SP_GetClientActivityGrid_Dig,
                    parameters,
                    cancellationToken);

                return await ReadGridAsync<ClientActivityResponseDto>(result, page, pageSize);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "GetActivityGridAsync | Error. ClientId: {ClientId}", clientId);
                throw;
            }
        }

        //helper
        private static async Task<PagedResponseDto<T>> ReadGridAsync<T>(SqlMapper.GridReader result, int page, int pageSize)
        {
            var items = (await result.ReadAsync<T>()).ToList();                 // Result 1
            var totalCount = await result.ReadFirstAsync<int>();                // Result 2
            var columns = (await result.ReadAsync<GridColumnDto>()).ToList();   // Result 3
            var actionRows = (await result.ReadAsync<GridActionRow>()).ToList();// Result 4
            var filterRows = (await result.ReadAsync<GridFilterRow>()).ToList();// Result 5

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
                    : new ActionHideWhenDto { Field = x.HideWhenField, Value = x.HideWhenEquals }
            }).ToList();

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
