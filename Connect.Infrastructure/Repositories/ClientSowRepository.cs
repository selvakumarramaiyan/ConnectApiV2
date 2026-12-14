using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using System.Data;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Infrastructure.Repositories
{
    public class ClientSowRepository( ConnectDBContext context, ILogger<ClientSowRepository> logger, IMapper mapper, DapperContext dapperContext) : IClientSowRepository
    {
        public async Task<PagedResponseDto<ClientSowResponseDto>> GetGridAsync(
    int clientId,
    int page,
    int pageSize,
    string? search,
    string? sortBy,
    string? sortDirection,
    bool includeInactive,
    int? processId,
    CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientSowGridAsync | ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
                clientId, page, pageSize);

            var parameters = new DynamicParameters();

            parameters.Add("@ClientId", clientId, DbType.Int32);
            parameters.Add("@Page", page, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@Search", search, DbType.String, size: 200);
            parameters.Add("@SortBy", sortBy, DbType.String, size: 50);
            parameters.Add("@SortDirection", sortDirection, DbType.String, size: 4);
            parameters.Add("@IncludeInactive", includeInactive, DbType.Boolean);
            parameters.Add("@ProcessId", processId, DbType.Int32);

            logger.LogInformation(
                "STEP:[2] | GetClientSowGridAsync | Executing {StoredProcedure}",
                StoredProcedureNames.Clients.SP_GetClientSowGrid_Dig);

            using var result =
                await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.Clients.SP_GetClientSowGrid_Dig,
                    parameters,
                    cancellationToken);

            // Result 1: SOW records
            var items = (await result
                .ReadAsync<ClientSowResponseDto>())
                .ToList();

            // Result 2: Total count
            var totalCount = await result.ReadFirstAsync<int>();

            // Result 3: Grid columns
            var columns = (await result
                .ReadAsync<GridColumnDto>())
                .ToList();

            // Result 4: Grid actions
            var actionRows = (await result
                .ReadAsync<GridActionRow>())
                .ToList();

            var actions = actionRows.Select(x => new GridActionDto
            {
                FieldName = x.FieldName,
                Label = x.Label,
                Type = x.Type,
                Method = x.Method,
                Variant = x.Variant ?? "default",
                Icon = x.Icon,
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
            var filters = (await result
                .ReadAsync<GridFilterDto>())
                .ToList();

            logger.LogInformation(
                "STEP:[3] | GetClientSowGridAsync | Items: {Items}, TotalCount: {TotalCount}",
                items.Count, totalCount);

            return new PagedResponseDto<ClientSowResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Columns = columns,
                Actions = actions,
                Filters = filters
            };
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
    }
}
