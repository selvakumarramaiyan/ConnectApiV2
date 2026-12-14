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
    public class ClientOtherDocRepository( ConnectDBContext context, ILogger<ClientOtherDocRepository> logger, IMapper mapper, DapperContext dapperContext) : IClientOtherDocRepository
    {
        public async Task<PagedResponseDto<ClientOtherDocResponseDto>> GetGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool includeInactive, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientOtherDocGridAsync | ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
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
                "STEP:[2] | GetClientOtherDocGridAsync | Executing {StoredProcedure}",
                StoredProcedureNames.Clients.SP_GetClientOtherDocGrid_Dig);

            using var result =
                await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.Clients.SP_GetClientOtherDocGrid_Dig,
                    parameters,
                    cancellationToken);

            // Result 1: Other Document records
            var items = (await result
                .ReadAsync<ClientOtherDocResponseDto>())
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
                "STEP:[3] | GetClientOtherDocGridAsync | Items: {Items}, TotalCount: {TotalCount}",
                items.Count, totalCount);

            return new PagedResponseDto<ClientOtherDocResponseDto>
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
    }
}
