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

namespace Connect.Infrastructure.Repositories
{
    public class ClientCompiledRepository(ConnectDBContext context, ILogger<ClientCompiledRepository> logger, IMapper mapper) : IClientCompiledRepository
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
                    Psid=process.Psid,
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
        public Task<string?> GetClientCompiledProcessNameAsync(int compiledId, int clientId, CancellationToken cancellationToken = default)
        {
            return context.ClientCompiledRecords
                .AsNoTracking()
                .Where(x => x.CompiledId == compiledId && x.ClientId == clientId && x.ParentId == null && x.Active == 1)
                .Select(x => x.Process)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
