using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Globalization;


namespace Connect.Infrastructure.Repositories
{
    public class ClientCompiledRepository(ConnectDBContext context, ILogger<ClientCompiledRepository> logger, IMapper mapper, DapperContext dapperContext) : IClientCompiledRepository
    {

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
        public async Task<List<ClientProcessResponseDto>> GetClientCompiledByClientIdAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default)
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
                    Psid = process.Psid,
                    Process = process.Process,
                    Active = process.Active,
                    EffDate = process.EffDate,
                    Fte = process.Fte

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
        public async Task<List<ClientSubProcessResponseDto>> GetClientCompiledSubProcessesAsync(int clientId, int? parentId, bool includeInactive, CancellationToken cancellationToken = default)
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
                    on subProcess.ParentId equals (int?)process.Psid into processJoin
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
        public Task<string?> GetClientCompiledProcessNameAsync(int compiledId, int clientId, CancellationToken cancellationToken = default)
        {
            return context.ClientCompiledRecords
                .AsNoTracking()
                .Where(x => x.CompiledId == compiledId && x.ClientId == clientId && x.ParentId == null && x.Active == 1)
                .Select(x => x.Process)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<List<DropdownItemDto>> GetUserAssignedProcessesAsync(int clientId, int actorUserId, CancellationToken cancellationToken = default)
        {
            const string operation = nameof(GetUserAssignedProcessesAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | ClientId: {ClientId}, UserId: {UserId}",
                operation, clientId, actorUserId);

            // STEP 2 - Fetch active user assignments
            string userId = actorUserId.ToString(CultureInfo.InvariantCulture);

            var assignments = await context.UserProcessAssignment
                .AsNoTracking()
                .Where(x =>
                    x.ClientID == clientId &&
                    x.UserID == userId &&
                    x.Active)
                .Select(x => x.ProcessAssigned)
                .ToListAsync(cancellationToken);

            // STEP 3 - Convert comma-separated CompiledIDs into integers
            int[] assignedIds = assignments
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .SelectMany(x => x.Split(
                    ',',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries))
                .Select(x => int.TryParse(
                    x,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int id) ? id : 0)
                .Where(id => id > 0)
                .Distinct()
                .ToArray();

            if (assignedIds.Length == 0)
            {
                logger.LogInformation(
                    "STEP:[3] | {Operation} | No assigned processes found.",
                    operation);

                return [];
            }

            // STEP 4 - Fetch matching processes for the selected client
            var processes = await context.ClientCompiledRecords
                .AsNoTracking()
                .Where(x =>
                    x.ClientId == clientId &&
                    assignedIds.Contains(x.CompiledId) &&
                    x.ParentId == null &&
                    x.Psid != null &&
                    x.Process != null &&
                    x.Process != "" &&
                    (x.Active == null || x.Active == 1))
                .OrderBy(x => x.Process)
                .Select(x => new DropdownItemDto
                {
                    Id = x.CompiledId,
                    Item = x.Process!
                })
                .ToListAsync(cancellationToken);

            logger.LogInformation(
                "STEP:[4] | {Operation} | RetrievedCount: {Count}",
                operation, processes.Count);

            return processes;
        }
        public Task<bool> ProcessExistsAsync(int clientId, string processName, int? excludeCompiledId, CancellationToken ct)
        {
            var name = processName.Trim();

            return context.ClientCompiledRecords
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Active == 1 &&
                    x.ClientId == clientId &&
                    x.ParentId == null &&
                    x.Process != null &&
                    x.Process.Trim() == name &&
                    (!excludeCompiledId.HasValue ||
                     x.CompiledId != excludeCompiledId.Value),
                    ct);
        }
        public Task<bool> SubProcessExistsAsync(int clientId, int parentId, string subProcessName, int? excludeCompiledId, CancellationToken ct)
        {
            var name = subProcessName.Trim();

            return context.ClientCompiledRecords
                .AsNoTracking()
                .AnyAsync(x =>
                     x.Active == 1 &&
                    x.ClientId == clientId &&
                    x.ParentId == parentId &&
                    x.SubProcess != null &&
                    x.SubProcess.Trim() == name &&
                    (!excludeCompiledId.HasValue ||
                     x.CompiledId != excludeCompiledId.Value),
                    ct);
        }
        public async Task<PagedResponseDto<ClientProcessResponseDto>> GetProcessGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetProcessGridAsync | ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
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
                parameters.Add("@Active", active == true ? 1 : (int?)null, DbType.Int32);

                DefaultTypeMap.MatchNamesWithUnderscores = true;

                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.ClientComplied.SP_GetClientProcessGrid_Dig,
                    parameters,
                    cancellationToken);

                return await ReadGridAsync<ClientProcessResponseDto>(result, page, pageSize);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "GetProcessGridAsync | Error. ClientId: {ClientId}", clientId);
                throw;
            }
        }
        public async Task<PagedResponseDto<ClientSubProcessResponseDto>> GetSubProcessGridAsync(int clientId, int? parentId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetSubProcessGridAsync | ClientId: {ClientId}, ParentId: {ParentId}, Page: {Page}, PageSize: {PageSize}",
                clientId, parentId, page, pageSize);

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ClientId", clientId, DbType.Int32);
                parameters.Add("@ParentId", parentId, DbType.Int32);
                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);
                parameters.Add("@Search", search, DbType.String);
                parameters.Add("@SortBy", sortBy, DbType.String);
                parameters.Add("@SortDirection", sortDirection, DbType.String);
                parameters.Add("@Active", active == true ? 1 : (int?)null, DbType.Int32);

                DefaultTypeMap.MatchNamesWithUnderscores = true;

                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.ClientComplied.SP_GetClientSubProcessGrid_Dig,
                    parameters,
                    cancellationToken);

                return await ReadGridAsync<ClientSubProcessResponseDto>(result, page, pageSize);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "GetSubProcessGridAsync | Error. ClientId: {ClientId}", clientId);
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
