using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Connect.Infrastructure.Repositories
{
    public sealed class ClientRepository(ConnectDBContext context, ILogger<ClientRepository> logger) : IClientRepository
    {
        public async Task AddAsync(Client client, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Adding client entity.");

            await context.Clients.AddAsync(client, cancellationToken);
        }

        public Task<Client?> GetTrackedByIdAsync(int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetTrackedByIdAsync | ClientId: {ClientId}",
                clientId);

            return context.Clients.FirstOrDefaultAsync(x => x.ClientId == clientId, cancellationToken);
        }

        public Task<ClientDemographicsResponseDto?> GetByIdAsync(int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | ClientId: {ClientId}", clientId);

            return context.Clients
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .Select(x => new ClientDemographicsResponseDto
                {
                    ClientId = x.ClientId,
                    ClientName = x.ClientName,
                    Industry = x.Industry,
                    Address = x.Address,
                    City = x.City,
                    State = x.State,
                    Zip = x.Zip,
                    PhoneNo = x.PhoneNo,
                    Logos = x.Logos,
                    Status = x.Status,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    Active = x.Active,
                    TypeOfClient = x.TypeOfClient,

                    ContactFirstName = x.ContactFirstName,
                    ContactLastName = x.ContactLastName,
                    ContactEmail = x.ContactEmail,
                    ContactPhone = x.ContactPhone,

                    Createdby = x.Createdby,
                    Createddate = x.Createddate,
                    Updatedby = x.Updatedby,
                    Updateddate = x.Updateddate,
                    ContactUpdatedby = x.ContactUpdatedby,
                    ContactUpdateddate = x.ContactUpdateddate
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
