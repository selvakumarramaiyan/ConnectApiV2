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
    public class ClientMsaRepository(ConnectDBContext context, ILogger<ClientMsaRepository> logger, IMapper mapper) : IClientMsaRepository
    {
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
