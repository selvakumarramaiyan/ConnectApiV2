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
    public class ClientProcessManagerRepository(ConnectDBContext dbContext, IMapper mapper , ILogger<ClientProcessManagerRepository> logger , DapperContext dapperContext) : IClientProcessManagerRepository
    {
        public async Task<List<ClientProcessManagerResponseDto>> GetAllAsync(int? clientId, int? processId, int? managerUserId, int? userId, bool? active, CancellationToken ct)
        {
            var query = dbContext.ClientProcessManagers.AsNoTracking().AsQueryable();

            if (clientId.HasValue) query = query.Where(x => x.ClientId == clientId);
            if (processId.HasValue) query = query.Where(x => x.ProcessId == processId);
            if (managerUserId.HasValue) query = query.Where(x => x.ManagerUserId == managerUserId);
            if (userId.HasValue) query = query.Where(x => x.UserId == userId);
            if (active.HasValue) query = query.Where(x => x.Active == (active.Value ? 1 : 0));

            return await query
                .OrderByDescending(x => x.Id)
                .ProjectTo<ClientProcessManagerResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(ct);
        }
        public Task<ClientProcessManagerResponseDto?> GetByIdAsync(int id, CancellationToken ct)
            => dbContext.ClientProcessManagers
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ProjectTo<ClientProcessManagerResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(ct);
        public Task<ClientProcessManager?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken ct)
            => dbContext.ClientProcessManagers
                .FirstOrDefaultAsync(x => x.Id == id && (!activeOnly || x.Active == 1), ct);
        public Task<bool> ExistsAsync(int clientId, int processId, int managerUserId, int userId, int? excludeId, CancellationToken ct)
            => dbContext.ClientProcessManagers.AnyAsync(x =>
                x.ClientId == clientId &&
                x.ProcessId == processId &&
                x.ManagerUserId == managerUserId &&
                x.UserId == userId &&
                x.Active == 1 &&
                (excludeId == null || x.Id != excludeId), ct);
        public async Task AddAsync(ClientProcessManager entity, CancellationToken ct)
            => await dbContext.ClientProcessManagers.AddAsync(entity, ct);
        public async Task<PagedResponseDto<ClientProcessManagerResponseDto>> GetGridAsync( int? clientId, int? processId, int? managerUserId, int? userId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetGridAsync | ClientId: {ClientId}, ProcessId: {ProcessId}, ManagerUserId: {ManagerUserId}, UserId: {UserId}, Page: {Page}, PageSize: {PageSize}",
                clientId, processId, managerUserId, userId, page, pageSize);

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ClientId", clientId, DbType.Int32);
                parameters.Add("@ProcessId", processId, DbType.Int32);
                parameters.Add("@ManagerUserId", managerUserId, DbType.Int32);
                parameters.Add("@UserId", userId, DbType.Int32);
                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);
                parameters.Add("@Search", search, DbType.String);
                parameters.Add("@SortBy", sortBy, DbType.String);
                parameters.Add("@SortDirection", sortDirection, DbType.String);
                parameters.Add("@Active", active == true ? 1 : (int?)null, DbType.Int32);

                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.ClientProcessManagers.SP_GetClientProcessManagerGrid_Dig,
                    parameters,
                    cancellationToken);

                return await ReadGridAsync<ClientProcessManagerResponseDto>(result, page, pageSize);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "GetGridAsync | Error fetching process manager grid. ClientId: {ClientId}", clientId);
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
