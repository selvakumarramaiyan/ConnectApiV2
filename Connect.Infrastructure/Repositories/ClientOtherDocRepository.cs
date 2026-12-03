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
    public class ClientOtherDocRepository(ConnectDBContext context, ILogger<ClientOtherDocRepository> logger, IMapper mapper) : IClientOtherDocRepository
    {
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
