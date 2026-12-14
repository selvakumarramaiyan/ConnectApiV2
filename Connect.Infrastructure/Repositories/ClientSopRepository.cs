using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using System.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Infrastructure.Repositories
{
    public class ClientSopRepository( ConnectDBContext context, ILogger<ClientSopRepository> logger, IMapper mapper, DapperContext dapperContext) : IClientSopRepository
    {
        public async Task<PagedResponseDto<ClientSopResponseDto>> GetGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientSopGridAsync | ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
                clientId, page, pageSize);

            var parameters = new DynamicParameters();

            parameters.Add("@ClientId", clientId, DbType.Int32);
            parameters.Add("@Page", page, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@Search", search, DbType.String, size: 200);
            parameters.Add("@SortBy", sortBy, DbType.String, size: 50);
            parameters.Add("@SortDirection", sortDirection, DbType.String, size: 4);
            parameters.Add("@IncludeInactive", includeInactive, DbType.Boolean);

            logger.LogInformation(
                "STEP:[2] | GetClientSopGridAsync | Executing {StoredProcedure}",
                StoredProcedureNames.Clients.SP_GetClientSopGrid_Dig);

            using var result =
                await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.Clients.SP_GetClientSopGrid_Dig,
                    parameters,
                    cancellationToken);

            // Result 1: SOP records
            var items = (await result
                .ReadAsync<ClientSopResponseDto>())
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
                "STEP:[3] | GetClientSopGridAsync | Items: {Items}, TotalCount: {TotalCount}",
                items.Count, totalCount);

            return new PagedResponseDto<ClientSopResponseDto>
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
        public async Task AddClientSopAsync(ClientSop sop, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | AddClientSopAsync | Adding SOP entity.");

            await context.ClientSops.AddAsync(sop, cancellationToken);
        }
        public Task<ClientSop?> GetTrackedClientSopByIdAsync(int sopId, int clientId, int? activityId, bool activeOnly, CancellationToken cancellationToken = default)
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
        public Task<ClientSopResponseDto?> GetClientSopByIdAsync(int sopId, CancellationToken cancellationToken = default)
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
