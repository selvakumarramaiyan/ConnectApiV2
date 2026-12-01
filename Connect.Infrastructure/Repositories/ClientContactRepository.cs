using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Connect.Infrastructure.Repositories
{
    public class ClientContactRepository(ConnectDBContext context, ILogger<ClientContactRepository> logger, IMapper mapper) : IClientContactRepository
    {
        public async Task ClientContactAddAsync(ClientContact contact, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Adding client contact entity.");

            await context.ClientContacts.AddAsync(contact, cancellationToken);
        }
        public Task<ClientContact?> GetTrackedClientContactActiveAsync(int ccid, int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedActiveAsync | Ccid: {Ccid}, ClientId: {ClientId}", ccid, clientId);

            return context.ClientContacts
                .FirstOrDefaultAsync(x => x.Ccid == ccid && x.ClientId == clientId && x.Active == 1, cancellationToken);
        }
        public Task<ClientContactResponseDto?> GetClientContactByIdAsync(int ccid, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Ccid: {Ccid}", ccid);

            return context.ClientContacts
                .AsNoTracking()
                .Where(x => x.Ccid == ccid && x.Active == 1)
                .ProjectTo<ClientContactResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public Task<List<ClientContactResponseDto>> GetClientContactByClientIdAsync(int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientContactByClientIdAsync | ClientId: {ClientId}", clientId);

            return context.ClientContacts
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && x.Active == 1)
                .OrderBy(x => x.ContactName)
                .ProjectTo<ClientContactResponseDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
