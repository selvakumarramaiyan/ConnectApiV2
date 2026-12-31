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
    public class ClientContactService(IClientContactRepository repository,IUnitOfWork unitOfWork, ILogger<ClientContactService> logger, IMapper mapper) : IClientContactService
    {
        public async Task<ServiceResultInfo<ClientContactSaveResponseDto>> ClientContactUpsertAsync(ClientContactRequestDto request, int ClientId, int ActorUserId, string ActorUsername, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientContactUpsertAsync);

            bool isCreated = request.Ccid == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Contact identification of method  completed. Ccid: {Ccid}, ClientId: {ClientId}, IsAdd: {IsCreated}",
                operationName, request.Ccid, ClientId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    ClientContact? contact;

                    if (isCreated)
                    {
                        contact = mapper.Map<ClientContact>(request);
                        contact.ClientId = ClientId;

                        contact.Active = 1;
                        contact.CreatedById = ActorUserId;
                        contact.CreatedByName = ActorUsername;
                        contact.CreatedDate = DateTime.Now;


                        await repository.ClientContactAddAsync(contact, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New contact Has been Added.", operationName);
                    }
                    else
                    {
                        contact = await repository.GetTrackedClientContactActiveAsync(request.Ccid, ClientId, ct);

                        if (contact is null)
                        {
                            return new ClientContactSaveResponseDto
                            {
                                Ccid = 0,
                                IsCreated = false
                            };
                        }

                        mapper.Map(request, contact);
                        contact.ClientId = ClientId;
                        contact.UpdatedById = ActorUserId;
                        contact.UpdatedByName = ActorUsername;
                        contact.UpdatedDate = DateTime.Now;

                        logger.LogInformation("STEP:[2] | {Operation} | Existing contact is updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. Ccid: {Ccid}, AffectedRows: {AffectedRows}",
                        operationName, contact.Ccid, affectedRows);

                    return new ClientContactSaveResponseDto
                    {
                        Ccid = contact.Ccid,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    if (data.Ccid <= 0)
                    {
                        return ServiceResultInfo<ClientContactSaveResponseDto>
                            .ErrorResult("Client contact not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientContactSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated
                                ? "Client contact created successfully."
                                : "Client contact updated successfully.",
                            data,
                            data.IsCreated
                                ? HttpStatusCode.Created
                                : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new
                {
                    request.Ccid,
                    ClientId,
                    IsCreated = isCreated
                },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientContactResponseDto>> GetClientContactByIdAsync(int ccid, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetClientContactByIdAsync);

            if (ccid <= 0)
            {
                return ServiceResultInfo<ClientContactResponseDto>.ErrorResult("Invalid Contact ID.", HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientContactResponseDto>(
                dbCall: ct => (repository.GetClientContactByIdAsync(ccid, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientContactResponseDto>
                            .ErrorResult("Client contact not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientContactResponseDto>
                        .SuccessResult("Client contact retrieved successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { Ccid = ccid },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientContactResponseDto>>> GetClientContactByClientIdAsync(int clientId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetClientContactByClientIdAsync);

            if (clientId <= 0)
            {
                return ServiceResultInfo<List<ClientContactResponseDto>>.ErrorResult("Invalid Client ID.", HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<List<ClientContactResponseDto>>(
                dbCall: ct => repository.GetClientContactByClientIdAsync(clientId, ct),
                resultHandler: data => ServiceResultInfo<List<ClientContactResponseDto>>
                    .SuccessResult("Client contacts retrieved successfully.", data),
                logger: logger,
                operationName: operationName,
                logContext: new { ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientContactDeleteResponseDto>> ClientContactDeleteAsync(int ccid, int clientId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientContactDeleteAsync);

            if (ccid <= 0)
            {
                return ServiceResultInfo<ClientContactDeleteResponseDto>.ErrorResult("Invalid Contact ID.", HttpStatusCode.BadRequest);
            }

            if (clientId <= 0)
            {
                return ServiceResultInfo<ClientContactDeleteResponseDto>.ErrorResult("Valid Client ID is required.", HttpStatusCode.BadRequest);
            }

            if (userId <= 0 || string.IsNullOrWhiteSpace(userName) || userName.Length > 500)
            {
                return ServiceResultInfo<ClientContactDeleteResponseDto>.ErrorResult("Valid User ID and User Name are required.", HttpStatusCode.BadRequest);
            }

            logger.LogInformation(
                "STEP:[1] | {Operation} | Validation completed. Ccid: {Ccid}, ClientId: {ClientId}",
                operationName, ccid, clientId);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var contact = await repository.GetTrackedClientContactActiveAsync(ccid, clientId, ct);

                    if (contact is null)
                    {
                        return new ClientContactDeleteResponseDto { Ccid = 0 };
                    }

                    // Soft delete
                    contact.Active = 0;
                    contact.UpdatedById = userId;
                    contact.UpdatedByName = userName.Trim();
                    contact.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[2] | {Operation} | Contact deactivated. Ccid: {Ccid}, AffectedRows: {AffectedRows}",
                        operationName, contact.Ccid, affectedRows);

                    return new ClientContactDeleteResponseDto { Ccid = contact.Ccid };
                },
                resultHandler: data =>
                {
                    if (data.Ccid <= 0)
                    {
                        return ServiceResultInfo<ClientContactDeleteResponseDto>
                            .ErrorResult("Client contact not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientContactDeleteResponseDto>
                        .SuccessResult("Client contact deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { Ccid = ccid, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<PagedResponseDto<ClientContactResponseDto>>> GetGridAsync(int clientId,int page,int pageSize,string? search,string? sortBy,string? sortDirection, bool? active ,CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            if (clientId <= 0)
            {
                return ServiceResultInfo<PagedResponseDto<ClientContactResponseDto>>
                    .ErrorResult("Invalid Client ID.", HttpStatusCode.BadRequest);
            }

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 1000);

            sortDirection = string.Equals(
                sortDirection, "DESC", StringComparison.OrdinalIgnoreCase)
                    ? "DESC"
                    : "ASC";

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<
                PagedResponseDto<ClientContactResponseDto>>(
                dbCall: ct => repository.GetGridAsync(
                    clientId, page, pageSize, search, sortBy, sortDirection, active, ct),

                resultHandler: data =>
                    ServiceResultInfo<PagedResponseDto<ClientContactResponseDto>>
                        .SuccessResult("Client contacts retrieved successfully.", data, HttpStatusCode.OK),

                logger: logger,
                operationName: operationName,
                logContext: new { ClientId = clientId, page, pageSize, search, sortBy, sortDirection },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<List<ClientContactDropdownResponseDto>>> GetClientContactDropdownAsync(
    int clientId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetClientContactDropdownAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | ClientId: {ClientId}",
                operationName, clientId);

            if (clientId <= 0)
            {
                return ServiceResultInfo<List<ClientContactDropdownResponseDto>>
                    .ErrorResult("Invalid Client ID.", HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<List<ClientContactDropdownResponseDto>>(
                dbCall: ct => repository.GetClientContactDropdownAsync(clientId, ct),
                resultHandler: data => ServiceResultInfo<List<ClientContactDropdownResponseDto>>
                    .SuccessResult("Client contact dropdown retrieved successfully.", data, HttpStatusCode.OK),
                logger: logger,
                operationName: operationName,
                logContext: new { ClientId = clientId },
                cancellationToken: cancellationToken);
        }
    }
}
