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
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Connect.Infrastructure.Repositories
{
    public class CAPALogRepository(ConnectDBContext context, ILogger<ClientRepository> logger, IMapper mapper) : ICAPALogRepository
    {

        public async Task<PagedResponseDto<CAPALogResponseDto>> GetGridAsync(int loggedInUserId,string roleId,int month,int year,int page,int pageSize,string? search,string? sortBy,string? sortDirection,long? capaId,long? referenceId,string? status,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "Fetching CAPA grid. UserId: {UserId}, RoleId: {RoleId}, Month: {Month}, Year: {Year}, Page: {Page}, PageSize: {PageSize}",
                loggedInUserId, roleId, month, year, page, pageSize);

            var connection = context.Database.GetDbConnection();
            var closeConnection = connection.State != ConnectionState.Open;

            try
            {
                if (closeConnection)
                    await connection.OpenAsync(cancellationToken);

                using var result = await connection.QueryMultipleAsync(
                    new CommandDefinition(
                        StoredProcedureNames.CAPA.SP_GetCAPALogGrid_Dig,
                        new
                        {
                            LoggedInUserId = loggedInUserId,
                            RoleId = roleId,
                            Month = month,
                            Year = year,
                            Page = page,
                            PageSize = pageSize,
                            Search = search,
                            SortBy = sortBy,
                            SortDirection = sortDirection,
                            CAPAID = capaId,
                            ReferenceID = referenceId,
                            Status = status
                        },
                        commandType: CommandType.StoredProcedure,
                        cancellationToken: cancellationToken));

                // Result 1: CAPA records
                var items = (await result.ReadAsync<CAPALogResponseDto>())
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
                            Value = x.HideWhenEquals
                        }
                }).ToList();

                return new PagedResponseDto<CAPALogResponseDto>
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
                logger.LogError(ex, "Error fetching CAPA grid data.");
                throw;
            }
            finally
            {
                if (closeConnection && connection.State == ConnectionState.Open)
                    await connection.CloseAsync();
            }
        }
        public async Task AddAsync(CAPALog entity,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | AddAsync | Adding CAPA entity.");

            await context.CAPALogs.AddAsync(entity, cancellationToken);
        }

            public Task<CAPALog?> GetTrackedByIdAsync(
                long capaId,
                CancellationToken cancellationToken = default)
            {
                logger.LogInformation(
                    "STEP:[1] | GetTrackedByIdAsync | CAPAID: {CAPAID}",
                    capaId);

                return context.CAPALogs.FirstOrDefaultAsync(
                    x => x.CAPAID == capaId && x.Active == true,
                    cancellationToken);
            }

            public Task<CAPALogResponseDto?> GetByIdAsync(
                long capaId,
                CancellationToken cancellationToken = default)
            {
                logger.LogInformation(
                    "STEP:[1] | GetByIdAsync | CAPAID: {CAPAID}",
                    capaId);

                return context.CAPALogs
                    .AsNoTracking()
                    .Where(x => x.CAPAID == capaId && x.Active == true)
                    .ProjectTo<CAPALogResponseDto>(
                        mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            public async Task<bool> DeleteAsync( long capaId, int userId, string Username, CancellationToken cancellationToken = default)
            {
                var entity = await GetTrackedByIdAsync(capaId, cancellationToken);

                if (entity is null)
                    return false;

                entity.Active = false;
                entity.ModifiedBy = userId;
            entity.ModifiedByName = Username;
            entity.DeletedBy = userId;
            entity.DeletedByName = Username;
            entity.DeletedDate = DateTime.Now;
                entity.ModifiedDate = DateTime.Now;

                return true;
            }

        //capa error master
        public async Task<List<CAPAErrorMaster>> GetCapaErrorAllAsync(CancellationToken ct)
        {
            return await context.Set<CAPAErrorMaster>()
                .AsNoTracking()
                .Include(x => x.ParentError)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.ErrorName)
                .ToListAsync(ct);
        }

        public async Task<CAPAErrorMaster?> GetCapaErrorByIdAsync(
            int id, CancellationToken ct)
        {
            return await context.Set<CAPAErrorMaster>()
                .AsNoTracking()
                .Include(x => x.ParentError)
                .FirstOrDefaultAsync(x => x.ErrorId == id, ct);
        }

        public async Task<CAPAErrorMaster?> GetCapaErrorTrackedByIdAsync(
            int id, CancellationToken ct)
        {
            return await context.Set<CAPAErrorMaster>()
                .FirstOrDefaultAsync(x => x.ErrorId == id, ct);
        }

        public async Task AddCapaErrorAsync(CAPAErrorMaster entity, CancellationToken ct)
        {
            await context.Set<CAPAErrorMaster>().AddAsync(entity, ct);
        }

        public async Task<bool> ExistsAsync(
            string errorName,
            int? parentErrorId,
            int excludeId,
            CancellationToken ct)
        {
            return await context.Set<CAPAErrorMaster>()
                .AnyAsync(x =>
                    x.ErrorId != excludeId &&
                    x.Active &&
                    x.ErrorName == errorName &&
                    x.ParentErrorId == parentErrorId,
                    ct);
        }

        public async Task<bool> ParentExistsAsync(
            int parentId, CancellationToken ct)
        {
            return await context.Set<CAPAErrorMaster>()
                .AnyAsync(x => x.ErrorId == parentId && x.Active, ct);
        }

        public async Task<bool> HasChildrenAsync(
            int errorId, CancellationToken ct)
        {
            return await context.Set<CAPAErrorMaster>()
                .AnyAsync(x => x.ParentErrorId == errorId && x.Active, ct);
        }
    }

   
}
