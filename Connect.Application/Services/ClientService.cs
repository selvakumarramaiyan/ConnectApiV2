using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Connect.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services
{
    public class ClientService(IClientRepository repository, 
        IUnitOfWork unitOfWork, ILogger<ClientService> logger) : IClientService
    {
        public async Task<ServiceResultInfo<ClientSaveResponseDto>> UpsertAsync(ClientDemographicsRequestDto request, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

            if (request is null)
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult("Client details are required.", HttpStatusCode.BadRequest);
            }

            if (request.ClientId < 0)
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult("Invalid Client ID.", HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.ClientName) ||
                string.IsNullOrWhiteSpace(request.Address) ||
                string.IsNullOrWhiteSpace(request.City) ||
                string.IsNullOrWhiteSpace(request.State) ||
                string.IsNullOrWhiteSpace(request.Zip))
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult("Client Name, Address, City, State and Zip are required.",
                        HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.TypeOfClient))
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult(
                        "Type of Client is required.", HttpStatusCode.BadRequest);
            }

            if (!request.StartDate.HasValue)
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult(
                        "Effective Date is required.", HttpStatusCode.BadRequest);
            }

            if (request.Active is not (0 or 1))
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult(
                        "Active must be 0 or 1.", HttpStatusCode.BadRequest);
            }

            if (request.Active == 0 && !request.EndDate.HasValue)
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult(
                        "Termination Date is required when client is inactive.", HttpStatusCode.BadRequest);
            }

            if (request.EndDate.HasValue &&
                request.EndDate.Value.Date < request.StartDate.Value.Date)
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult(
                        "Termination Date cannot be earlier than Effective Date.",
                        HttpStatusCode.BadRequest);
            }

            if (request.UserId <= 0)
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult(
                        "Valid User ID is required.",
                        HttpStatusCode.BadRequest);
            }

            if (request.Industry?.Length > 500 || request.Address.Length > 500 ||
                request.City.Length > 500 || request.State.Length > 50 ||
                request.Zip.Length > 50 || request.PhoneNo?.Length > 50 || request.Logos?.Length > 500)
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult(
                        "One or more fields exceed the database column length.",
                        HttpStatusCode.BadRequest);
            }

            bool isCreated = request.ClientId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Client validation completed. " +
                "ClientId: {ClientId}, IsCreated: {IsCreated}",
                operationName,
                request.ClientId,
                isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    Client client;

                    if (isCreated)
                    {
                        client = new Client
                        {
                            Createdby = request.UserId,
                            Createddate = DateTime.Now
                        };

                        ApplyDetails(client, request);

                        await repository.AddAsync(client, ct);

                        logger.LogInformation(
                            "STEP:[2] | {Operation} | New client tracked.",
                            operationName);
                    }
                    else
                    {
                        client = await repository.GetTrackedByIdAsync(request.ClientId, ct);

                        if (client is null)
                        {
                            return new ClientSaveResponseDto
                            {
                                ClientId = 0,
                                IsCreated = false
                            };
                        }

                        ApplyDetails(client, request);

                        client.Updatedby = request.UserId;
                        client.Updateddate = DateTime.Now;

                        logger.LogInformation("STEP:[2] | {Operation} | Existing client updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation("STEP:[3] | {Operation} | Save completed. " +
                        "ClientId: {ClientId}, AffectedRows: {AffectedRows}",
                        operationName, client.ClientId, affectedRows);

                    return new ClientSaveResponseDto
                    {
                        ClientId = client.ClientId,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    if (data.ClientId <= 0)
                    {
                        return ServiceResultInfo<ClientSaveResponseDto>
                            .ErrorResult(
                                "Client not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated
                                ? "Client created successfully."
                                : "Client updated successfully.",
                            data,
                            data.IsCreated
                                ? HttpStatusCode.Created
                                : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new
                {
                    request.ClientId,
                    IsCreated = isCreated
                },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<ClientDemographicsResponseDto>> GetByIdAsync(
            int clientId,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetByIdAsync);

            if (clientId <= 0)
            {
                return ServiceResultInfo<ClientDemographicsResponseDto>.ErrorResult(
                        "Invalid Client ID.",
                        HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetByIdAsync(clientId, ct),
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientDemographicsResponseDto>
                            .ErrorResult("Client not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientDemographicsResponseDto>
                        .SuccessResult("Client details retrieved successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { ClientId = clientId },
                cancellationToken: cancellationToken);
        }

        private static void ApplyDetails(Client client, ClientDemographicsRequestDto request)
        {
            client.ClientName = request.ClientName.Trim();
            client.Industry = request.Industry?.Trim();
            client.Address = request.Address.Trim();
            client.City = request.City.Trim();
            client.State = request.State.Trim();
            client.Zip = request.Zip.Trim();
            client.PhoneNo = request.PhoneNo?.Trim();
            client.Logos = request.Logos?.Trim();
            client.Status = request.Status;
            client.StartDate = request.StartDate;
            client.EndDate = request.Active == 1 ? null : request.EndDate;
            client.Active = request.Active;
            client.TypeOfClient = request.TypeOfClient.Trim();
        }
    }
}
