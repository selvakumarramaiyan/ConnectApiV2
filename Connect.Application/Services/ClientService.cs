using AutoMapper;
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
    public class ClientService(IClientRepository repository, IUnitOfWork unitOfWork, ILogger<ClientService> logger, IMapper mapper) : IClientService
    {
        public async Task<ServiceResultInfo<ClientSaveResponseDto>> UpsertAsync(ClientDemographicsRequestDto request, int userID, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

            if (request is null)
            {
                return ServiceResultInfo<ClientSaveResponseDto>.ErrorResult("Client details are required.", HttpStatusCode.BadRequest);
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
                    Client? client;

                    if (isCreated)
                    {
                        logger.LogInformation(
                           "STEP:[2] | {Operation} | New client Has been Identified.",
                           operationName);
                        client = new Client
                        {
                            Active = 1,
                            Createdby = userID,
                            Createddate = DateTime.Now
                        };

                        // AutoMapper
                        mapper.Map(request, client);

                        await repository.AddAsync(client, ct);

                        logger.LogInformation(
                            "STEP:[3] | {Operation} | New client Has been added.",
                            operationName);
                    }
                    else
                    {
                        logger.LogInformation(
                        "STEP:[2] | {Operation} | Existing client Upadate Requested.",
                        operationName);
                        client = await repository.GetTrackedByIdAsync(request.ClientId, ct);

                        if (client is null)
                        {
                            return new ClientSaveResponseDto
                            {
                                ClientId = 0,
                                IsCreated = false
                            };
                        }
                        logger.LogInformation(
                      "STEP:[2a] | {Operation} | Existing client has been found.",
                      operationName);
                        // AutoMapper
                        mapper.Map(request, client);
                        if (request.Status != 1)
                        {
                            client.EndDate = request.EndDate;
                        }

                        client.Updatedby = userID;
                        client.Updateddate = DateTime.Now;

                        logger.LogInformation("STEP:[3] | {Operation} | Existing client updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation("STEP:[4] | {Operation} | Save completed. " +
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
        public async Task<ServiceResultInfo<ClientDemographicsResponseDto>> GetByIdAsync(int clientId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetByIdAsync);

            if (clientId <= 0)
            {
                return ServiceResultInfo<ClientDemographicsResponseDto>.ErrorResult(
                        "Invalid Client ID.",
                        HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientDemographicsResponseDto>(
                dbCall: ct => (repository.GetByIdAsync(clientId, ct))!,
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
        public async Task<ServiceResultInfo<ClientDeleteResponseDto>> DeleteAsync(int id,int userId,string deleteType,CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteAsync);

            if (id <= 0)
            {
                return ServiceResultInfo<ClientDeleteResponseDto>.ErrorResult(
                    "Valid ID is required.",
                    HttpStatusCode.BadRequest);
            }

            if (userId <= 0)
            {
                return ServiceResultInfo<ClientDeleteResponseDto>.ErrorResult(
                    "Valid User ID is required.",
                    HttpStatusCode.BadRequest);
            }

            var allowedTypes = new[] { "CLIENT", "PROCESS", "SUBPROCESS", "ACTIVITY" };

            if (string.IsNullOrWhiteSpace(deleteType) ||
                !allowedTypes.Contains(deleteType.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                return ServiceResultInfo<ClientDeleteResponseDto>.ErrorResult(
                    "Invalid delete type.",
                    HttpStatusCode.BadRequest);
            }

            deleteType = deleteType.Trim().ToUpperInvariant();

            logger.LogInformation(
                "STEP:[1] | {Operation} | Validation completed. Id: {Id}, DeleteType: {DeleteType}, UserId: {UserId}",
                operationName, id, deleteType, userId);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var deleteResult = await repository.DeleteClientHierarchyAsync(
                        id,
                        userId,
                        deleteType,
                        ct);

                    if (deleteResult is null || !deleteResult.Success)
                    {
                        return new ClientDeleteResponseDto { ClientId = 0 };
                    }

                    logger.LogInformation(
                        "STEP:[2] | {Operation} | Hierarchy deleted. Id: {Id}, DeleteType: {DeleteType}",
                        operationName, id, deleteType);

                    return new ClientDeleteResponseDto
                    {
                        ClientId = id
                    };
                },
                resultHandler: data =>
                {
                    if (data.ClientId <= 0)
                    {
                        return ServiceResultInfo<ClientDeleteResponseDto>
                            .ErrorResult(
                                "Record not found or already deleted.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientDeleteResponseDto>
                        .SuccessResult(
                            $"{deleteType} and related records deleted successfully.",
                            data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { Id = id, UserId = userId, DeleteType = deleteType },
                cancellationToken: cancellationToken);
        }        
        public async Task<ServiceResultInfo<PagedResponseDto<ClientDemographicsResponseDto>>> GetGridAsync(int page, int pageSize, string? search, string? sortBy, string? sortDirection, CancellationToken cancellationToken = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            sortDirection = string.Equals(
                sortDirection, "DESC",
                StringComparison.OrdinalIgnoreCase)
                    ? "DESC"
                    : "ASC";
            try
            {

                return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                     dbCall: async ct =>
                     {
                         return await repository.GetGridAsync(page, pageSize, search, sortBy, sortDirection, ct);
                     },
                         resultHandler: data => ServiceResultInfo<PagedResponseDto<ClientDemographicsResponseDto>>
                             .SuccessResult("Clients retrieved successfully.", data, HttpStatusCode.OK),
                         logger: logger,
                         operationName: "GetGridAsync",
                         logContext: new { page, pageSize, search, sortBy, sortDirection },
                         cancellationToken: cancellationToken);
            }


            catch (Exception ex)
            {
                logger.LogError(ex, "Demo grid service failed.");
                throw;
            }
        }
        public async Task<ServiceResultInfo<List<ClientDropdownResponseDto>>> GetAllAsync( CancellationToken ct = default)
        {
            const string operation = nameof(GetAllAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received.",
                operation);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async token =>
                {
                    logger.LogInformation(
                        "STEP:[2] | {Operation} | Fetching client lookup records.",
                        operation);

                    var clients = await repository.GetAllAsync(token);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Records retrieved. Count: {Count}",
                        operation,
                        clients.Count);

                    return clients;
                },
                resultHandler: data =>
                    ServiceResultInfo<List<ClientDropdownResponseDto>>.SuccessResult(
                        "Client records retrieved successfully.",
                        data,
                        HttpStatusCode.OK),
                logger: logger,
                operationName: operation,
                cancellationToken: ct);
        }

    }
}
