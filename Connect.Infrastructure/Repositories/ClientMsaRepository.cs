using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using System.Data;

namespace Connect.Infrastructure.Repositories
{
    public class ClientMsaRepository(
        ConnectDBContext context,
        ILogger<ClientMsaRepository> logger,
        IMapper mapper,
        DapperContext dapperContext) : IClientMsaRepository
    {
        // Get MSA Global Grid
        public async Task<PagedResponseDto<ClientMsaResponseDto>> GetGridAsync(
            int clientId,
            int page,
            int pageSize,
            string? search,
            string? sortBy,
            string? sortDirection,
            bool includeInactive,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetGridAsync | Fetching MSA grid. ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
                clientId, page, pageSize);

            page = Math.Max(page, 1);
            pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

            var parameters = new DynamicParameters();

            parameters.Add("@ClientId", clientId, DbType.Int32);
            parameters.Add("@Page", page, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@Search", search, DbType.String);
            parameters.Add("@SortBy", sortBy, DbType.String);
            parameters.Add("@SortDirection", sortDirection, DbType.String);
            parameters.Add("@IncludeInactive", includeInactive, DbType.Boolean);

            logger.LogInformation(
                "STEP:[2] | GetGridAsync | Executing stored procedure. StoredProcedure: {StoredProcedure}",
                StoredProcedureNames.Clients.SP_GetClientMsaGrid_Dig);

            using var result =
                await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    StoredProcedureNames.Clients.SP_GetClientMsaGrid_Dig,
                    parameters,
                    cancellationToken);

            // Result Set 1: MSA records
            var items = (await result.ReadAsync<ClientMsaResponseDto>())
                .ToList();

            // Result Set 2: Total count
            var totalCount = await result.ReadFirstAsync<int>();

            // Result Set 3: Grid columns
            var columns = (await result.ReadAsync<GridColumnDto>())
                .ToList();

            // Result Set 4: Grid actions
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

            // Result Set 5: Grid filters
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
                "STEP:[3] | GetGridAsync | MSA grid retrieved. ClientId: {ClientId}, Items: {ItemCount}, TotalCount: {TotalCount}, Columns: {ColumnCount}, Actions: {ActionCount}, Filters: {FilterCount}",
                clientId, items.Count, totalCount, columns.Count,
                actions.Count, filters.Count);

            return new PagedResponseDto<ClientMsaResponseDto>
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

    }
}
