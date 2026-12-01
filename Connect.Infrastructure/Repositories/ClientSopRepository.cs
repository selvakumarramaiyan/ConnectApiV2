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
    public class ClientSopRepository(ConnectDBContext context, ILogger<ClientSopRepository> logger, IMapper mapper) : IClientSopRepository
    {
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
