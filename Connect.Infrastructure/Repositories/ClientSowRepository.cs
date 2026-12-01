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
    public class ClientSowRepository(ConnectDBContext context, ILogger<ClientSowRepository> logger, IMapper mapper) : IClientSowRepository
    {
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
