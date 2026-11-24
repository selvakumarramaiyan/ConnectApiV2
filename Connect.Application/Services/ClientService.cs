using AutoMapper;
using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Connect.Application.Mappings;
using Connect.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Connect.Application.Services
{
    public class ClientService(IClientRepository repository, IFileStorageService fileStorage, IUnitOfWork unitOfWork, ILogger<ClientService> logger, IMapper mapper) : IClientService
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
        public async Task<ServiceResultInfo<ClientDeleteResponseDto>> ClientDeleteAsync(int clientId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientDeleteAsync);

            if (clientId <= 0)
            {
                return ServiceResultInfo<ClientDeleteResponseDto>.ErrorResult("Valid Client ID is required.", HttpStatusCode.BadRequest);
            }

            if (userId <= 0 || string.IsNullOrWhiteSpace(userName) || userName.Length > 500)
            {
                return ServiceResultInfo<ClientDeleteResponseDto>.ErrorResult("Valid User ID and User Name are required.", HttpStatusCode.BadRequest);
            }

            logger.LogInformation(
                "STEP:[1] | {Operation} | Validation completed.  ClientId: {ClientId}",
                operationName, clientId);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var Client = await repository.GetTrackedByIdAsync(clientId, ct);

                    if (Client is null)
                    {
                        return new ClientDeleteResponseDto { ClientId = 0 };
                    }

                    // Soft delete
                    Client.Active = 0;
                    Client.Updatedby = userId;
                    Client.Updateddate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[2] | {Operation} | Contact deactivated. Ccid: {Ccid}, AffectedRows: {AffectedRows}",
                        operationName, Client.ClientId, affectedRows);

                    return new ClientDeleteResponseDto { ClientId = Client.ClientId };
                },
                resultHandler: data =>
                {
                    if (data.ClientId <= 0)
                    {
                        return ServiceResultInfo<ClientDeleteResponseDto>
                            .ErrorResult("Client contact not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientDeleteResponseDto>
                        .SuccessResult("Client contact deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientContactSaveResponseDto>> ClientContactUpsertAsync(ClientContactRequestDto request, int ActorUserId, string ActorUsername, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientContactUpsertAsync);


            bool isCreated = request.Ccid == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Contact identification of method  completed. Ccid: {Ccid}, ClientId: {ClientId}, IsAdd: {IsCreated}",
                operationName, request.Ccid, request.ClientId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    ClientContact? contact;

                    if (isCreated)
                    {
                        contact = mapper.Map<ClientContact>(request);

                        contact.Active = 1;
                        contact.CreatedById = ActorUserId;
                        contact.CreatedByName = ActorUsername;
                        contact.CreatedDate = DateTime.Now;


                        await repository.ClientContactAddAsync(contact, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New contact Has been Added.", operationName);
                    }
                    else
                    {
                        contact = await repository.GetTrackedClientContactActiveAsync(request.Ccid, request.ClientId, ct);

                        if (contact is null)
                        {
                            return new ClientContactSaveResponseDto
                            {
                                Ccid = 0,
                                IsCreated = false
                            };
                        }

                        mapper.Map(request, contact);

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
                    request.ClientId,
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
        public async Task<ServiceResultInfo<ClientProcessSaveResponseDto>> ClientCompiledUpsertAsync(ClientProcessRequestDto request, int userID, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientCompiledUpsertAsync);

            bool isCreated = request.CompiledId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}, IsCreated: {IsCreated}",
                operationName, request.CompiledId, request.ClientId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    ClientCompiled? compiled;

                    if (isCreated)
                    {
                        compiled = mapper.Map<ClientCompiled>(request);

                        compiled.Psid = await repository.GetNextClientCompiledPsidAsync(ct);
                        compiled.ProcessCreatedBy = userID;
                        compiled.ProcessCreatedDate = DateTime.Now;

                        await repository.AddClientCompiledAsync(compiled, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New process tracked. Psid: {Psid}", operationName, compiled.Psid);
                    }
                    else
                    {
                        compiled = await repository.GetTrackedClientCompiledByIdAsync(request.CompiledId, request.ClientId, activeOnly: false, ct);

                        if (compiled is null)
                        {
                            return new ClientProcessSaveResponseDto { CompiledId = 0, IsCreated = false };
                        }

                        mapper.Map(request, compiled);

                        compiled.ProcessUpdatedBy = userID;
                        compiled.ProcessUpdatedDate = DateTime.Now;

                        logger.LogInformation("STEP:[2] | {Operation} | Existing process updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. CompiledId: {CompiledId}, AffectedRows: {AffectedRows}",
                        operationName, compiled.CompiledId, affectedRows);

                    return new ClientProcessSaveResponseDto
                    {
                        CompiledId = compiled.CompiledId,
                        Psid = compiled.Psid,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    if (data.CompiledId <= 0)
                    {
                        return ServiceResultInfo<ClientProcessSaveResponseDto>
                            .ErrorResult("Process not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientProcessSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Process created successfully." : "Process updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { request.CompiledId, request.ClientId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientProcessResponseDto>> GetClientCompiledByIdAsync(int compiledId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientProcessResponseDto>(
                dbCall: ct => (repository.GetClientCompiledByIdAsync(compiledId, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientProcessResponseDto>
                            .ErrorResult("Process not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientProcessResponseDto>
                        .SuccessResult("Process retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientCompiledByIdAsync),
                logContext: new { CompiledId = compiledId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientProcessResponseDto>>> GetClientCompiledByClientIdAsync(int clientId, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientCompiledByClientIdAsync(clientId, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ClientProcessResponseDto>>
                    .SuccessResult("Processes retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetClientCompiledByClientIdAsync),
                logContext: new { ClientId = clientId, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientProcessDeleteResponseDto>> ClientCompiledDeleteAsync(int compiledId, int clientId, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientCompiledDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var compiled = await repository.GetTrackedClientCompiledByIdAsync(compiledId, clientId, activeOnly: true, ct);

                    if (compiled is null)
                    {
                        return new ClientProcessDeleteResponseDto { CompiledId = 0 };
                    }

                    // Soft delete
                    compiled.Active = 0;
                    compiled.ProcessUpdatedBy = userId;
                    compiled.ProcessUpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | Process deactivated. CompiledId: {CompiledId}, AffectedRows: {AffectedRows}",
                        operationName, compiled.CompiledId, affectedRows);

                    return new ClientProcessDeleteResponseDto { CompiledId = compiled.CompiledId };
                },
                resultHandler: data =>
                {
                    if (data.CompiledId <= 0)
                    {
                        return ServiceResultInfo<ClientProcessDeleteResponseDto>
                            .ErrorResult("Process not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientProcessDeleteResponseDto>
                        .SuccessResult("Process deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { CompiledId = compiledId, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSubProcessSaveResponseDto>> ClientCompiledSubProcessUpsertAsync(ClientSubProcessRequestDto request, int ActorUserId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientCompiledSubProcessUpsertAsync);

            bool isCreated = request.CompiledId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}, ParentId: {ParentId}, IsCreated: {IsCreated}",
                operationName, request.CompiledId, request.ClientId, request.ParentId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    ClientCompiled? compiled;

                    if (isCreated)
                    {
                        compiled = mapper.Map<ClientCompiled>(request);

                        compiled.SubprocessCreatedBy = ActorUserId;
                        compiled.SubprocessCreatedDate = DateTime.Now;

                        await repository.AddClientCompiledAsync(compiled, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New sub process tracked.", operationName);
                    }
                    else
                    {
                        compiled = await repository.GetTrackedClientCompiledByIdAsync(request.CompiledId, request.ClientId, activeOnly: false, ct);

                        if (compiled is null)
                        {
                            return new ClientSubProcessSaveResponseDto { CompiledId = 0, IsCreated = false };
                        }

                        mapper.Map(request, compiled);

                        compiled.SubprocessUpdatedBy = ActorUserId;
                        compiled.SubprocessUpdatedDate = DateTime.Now;

                        logger.LogInformation("STEP:[2] | {Operation} | Existing sub process updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. CompiledId: {CompiledId}, AffectedRows: {AffectedRows}",
                        operationName, compiled.CompiledId, affectedRows);

                    return new ClientSubProcessSaveResponseDto
                    {
                        CompiledId = compiled.CompiledId,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    if (data.CompiledId <= 0)
                    {
                        return ServiceResultInfo<ClientSubProcessSaveResponseDto>
                            .ErrorResult("Sub process not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSubProcessSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Sub process created successfully." : "Sub process updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { request.CompiledId, request.ClientId, request.ParentId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSubProcessResponseDto>> GetClientCompiledSubProcessByIdAsync(int compiledId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientSubProcessResponseDto>(
                dbCall: ct => (repository.GetClientCompiledSubProcessByIdAsync(compiledId, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientSubProcessResponseDto>
                            .ErrorResult("Sub process not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSubProcessResponseDto>
                        .SuccessResult("Sub process retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientCompiledSubProcessByIdAsync),
                logContext: new { CompiledId = compiledId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientSubProcessResponseDto>>> GetClientCompiledSubProcessByClientIdAsync(int clientId, int? parentId = null, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientCompiledSubProcessesAsync(clientId, parentId, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ClientSubProcessResponseDto>>
                    .SuccessResult("Sub processes retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetClientCompiledSubProcessByClientIdAsync),
                logContext: new { ClientId = clientId, ParentId = parentId, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientActivitySaveResponseDto>> ClientActivityUpsertAsync(ClientActivityRequestDto request, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientActivityUpsertAsync);

            bool isCreated = request.Aid == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. Aid: {Aid}, ClientId: {ClientId}, IsCreated: {IsCreated}",
                operationName, request.Aid, request.ClientId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    ActivityMaster? activity;

                    if (isCreated)
                    {
                        activity = mapper.Map<ActivityMaster>(request);
                        activity.Active = 1;
                        activity.AddedById = userId;
                        activity.AddedDate = DateTime.Now;

                        await repository.AddClientActivityAsync(activity, ct);

                        // First save generates AId.
                        await unitOfWork.SaveChangesAsync(ct);

                        // Same as the old "UPDATE ActivityId = AId" step.
                        activity.ActivityId = activity.Aid;

                        logger.LogInformation("STEP:[2] | {Operation} | New activity saved. Aid: {Aid}", operationName, activity.Aid);
                    }
                    else
                    {
                        activity = await repository.GetTrackedClientActivityByIdAsync(request.Aid, request.ClientId, activeOnly: false, ct);

                        if (activity is null)
                        {
                            return new ClientActivitySaveResponseDto { Aid = 0, IsCreated = false };
                        }

                        mapper.Map(request, activity);

                        activity.UpdatedById = userId;
                        activity.UpdatedDate = DateTime.Now;

                        logger.LogInformation("STEP:[2] | {Operation} | Existing activity updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. Aid: {Aid}, AffectedRows: {AffectedRows}",
                        operationName, activity.Aid, affectedRows);

                    return new ClientActivitySaveResponseDto
                    {
                        Aid = activity.Aid,
                        ActivityId = activity.ActivityId,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    if (data.Aid <= 0)
                    {
                        return ServiceResultInfo<ClientActivitySaveResponseDto>
                            .ErrorResult("Activity not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientActivitySaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Activity created successfully." : "Activity updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { request.Aid, request.ClientId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientActivityResponseDto>> GetClientActivityByIdAsync(int aid, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientActivityResponseDto>(
                dbCall: ct => (repository.GetClientActivityByIdAsync(aid, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientActivityResponseDto>
                            .ErrorResult("Activity not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientActivityResponseDto>
                        .SuccessResult("Activity retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientActivityByIdAsync),
                logContext: new { Aid = aid },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientActivityResponseDto>>> GetClientActivityByClientIdAsync(int clientId, int? processId = null, int? subProcessId = null, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientActivitiesAsync(clientId, processId, subProcessId, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ClientActivityResponseDto>>
                    .SuccessResult("Activities retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetClientActivityByClientIdAsync),
                logContext: new { ClientId = clientId, ProcessId = processId, SubProcessId = subProcessId, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientActivityDeleteResponseDto>> ClientActivityDeleteAsync(int aid, int clientId, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientActivityDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var activity = await repository.GetTrackedClientActivityByIdAsync(aid, clientId, activeOnly: true, ct);

                    if (activity is null)
                    {
                        return new ClientActivityDeleteResponseDto { Aid = 0 };
                    }

                    // Soft delete
                    activity.Active = 0;
                    activity.UpdatedById = userId;
                    activity.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | Activity deactivated. Aid: {Aid}, AffectedRows: {AffectedRows}",
                        operationName, activity.Aid, affectedRows);

                    return new ClientActivityDeleteResponseDto { Aid = activity.Aid };
                },
                resultHandler: data =>
                {
                    if (data.Aid <= 0)
                    {
                        return ServiceResultInfo<ClientActivityDeleteResponseDto>
                            .ErrorResult("Activity not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientActivityDeleteResponseDto>
                        .SuccessResult("Activity deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { Aid = aid, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSowSaveResponseDto>> ClientSowUpsertAsync(ClientSowRequestDto request, IReadOnlyList<ClientFileDto> files, int SowId, int UserID, string Username, CancellationToken cancellationToken = default)
        {
            string SowFolder = "SOW_PDF";

            const string operationName = nameof(ClientSowUpsertAsync);

            bool isCreated = SowId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. SowId: {SowId}, ClientId: {ClientId}, Files: {FileCount}, IsCreated: {IsCreated}",
                operationName, SowId, request.ClientId, files.Count, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var clientName = await repository.GetClientNameAsync(request.ClientId, ct);
                    var processName = await repository.GetClientCompiledProcessNameAsync(request.ProcessId, request.ClientId, ct);

                    if (clientName is null || processName is null)
                    {
                        return new ClientSowSaveResponseDto();
                    }

                    var savedPaths = new List<string>();
                    string? oldPath = null;
                    var sowIds = new List<int>();

                    try
                    {
                        if (isCreated)
                        {
                            var rows = new List<ClientSow>();

                            foreach (var file in files)
                            {
                                var storedPath = await fileStorage.SaveAsync(SowFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                // Typed overload: the request may be a derived form model.
                                var sow = mapper.Map<ClientSowRequestDto, ClientSow>(request);

                                sow.ClientName = clientName;
                                sow.ProcessName = processName;
                                sow.SowName = file.FileName;
                                sow.SowPath = storedPath;
                                sow.Active = 1;
                                sow.CreatedById = UserID;
                                sow.CreatedByName = Username;
                                sow.CreatedDate = DateTime.Now;

                                await repository.AddClientSowAsync(sow, ct);
                                rows.Add(sow);
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            sowIds = rows.Select(r => r.SowId).ToList();

                            logger.LogInformation("STEP:[2] | {Operation} | SOW rows created. Count: {Count}", operationName, sowIds.Count);
                        }
                        else
                        {
                            var sow = await repository.GetTrackedClientSowByIdAsync(SowId, request.ClientId, activeOnly: false, ct);

                            if (sow is null)
                            {
                                return new ClientSowSaveResponseDto();
                            }

                            mapper.Map(request, sow);

                            sow.ClientName = clientName;
                            sow.ProcessName = processName;
                            sow.UpdatedById = UserID;
                            sow.UpdatedByName = Username;
                            sow.UpdatedDate = DateTime.Now;

                            var file = files.FirstOrDefault();

                            if (file is not null)
                            {
                                var storedPath = await fileStorage.SaveAsync(SowFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                oldPath = sow.SowPath;
                                sow.SowName = file.FileName;
                                sow.SowPath = storedPath;
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            sowIds.Add(sow.SowId);

                            logger.LogInformation("STEP:[2] | {Operation} | SOW updated. SowId: {SowId}", operationName, sow.SowId);
                        }
                    }
                    catch
                    {
                        // Don't leave orphan files if the DB save failed.
                        foreach (var path in savedPaths)
                        {
                            fileStorage.Delete(path);
                        }
                        throw;
                    }

                    // Replaced file is removed only after the new one is committed.
                    if (oldPath is not null)
                    {
                        fileStorage.Delete(oldPath);
                    }

                    return new ClientSowSaveResponseDto { SowIds = sowIds, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.SowIds.Count == 0)
                    {
                        return ServiceResultInfo<ClientSowSaveResponseDto>
                            .ErrorResult("Client, process or SOW not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSowSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "SOW added successfully." : "SOW updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { SowId, request.ClientId, request.ProcessId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSowResponseDto>> GetClientSowByIdAsync(int sowId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientSowResponseDto>(
                dbCall: ct => (repository.GetClientSowByIdAsync(sowId, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientSowResponseDto>
                            .ErrorResult("SOW not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSowResponseDto>
                        .SuccessResult("SOW retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientSowByIdAsync),
                logContext: new { SowId = sowId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientSowResponseDto>>> GetClientSowByClientIdAsync(int clientId, int? processId = null, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientSowsAsync(clientId, processId, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ClientSowResponseDto>>
                    .SuccessResult("SOWs retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetClientSowByClientIdAsync),
                logContext: new { ClientId = clientId, ProcessId = processId, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSowDeleteResponseDto>> ClientSowDeleteAsync(int sowId, int clientId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientSowDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var sow = await repository.GetTrackedClientSowByIdAsync(sowId, clientId, activeOnly: true, ct);

                    if (sow is null)
                    {
                        return new ClientSowDeleteResponseDto { SowId = 0 };
                    }

                    // Soft delete: the row and the PDF are kept.
                    sow.Active = 0;
                    sow.UpdatedById = userId;
                    sow.UpdatedByName = userName.Trim();
                    sow.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | SOW deactivated. SowId: {SowId}, AffectedRows: {AffectedRows}",
                        operationName, sow.SowId, affectedRows);

                    return new ClientSowDeleteResponseDto { SowId = sow.SowId };
                },
                resultHandler: data =>
                {
                    if (data.SowId <= 0)
                    {
                        return ServiceResultInfo<ClientSowDeleteResponseDto>
                            .ErrorResult("SOW not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSowDeleteResponseDto>
                        .SuccessResult("SOW deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { SowId = sowId, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientMsaSaveResponseDto>> ClientMsaUpsertAsync(ClientMsaRequestDto request, IReadOnlyList<ClientFileDto> files, int MsaId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientMsaUpsertAsync);
            string MsaFolder = "MSA_PDF";


            bool isCreated = MsaId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. MsaId: {MsaId}, ClientId: {ClientId}, Files: {FileCount}, IsCreated: {IsCreated}",
                operationName, MsaId, request.ClientId, files.Count, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var clientName = await repository.GetClientNameAsync(request.ClientId, ct);

                    if (clientName is null)
                    {
                        return new ClientMsaSaveResponseDto();
                    }

                    var savedPaths = new List<string>();
                    string? oldPath = null;
                    var msaIds = new List<int>();

                    try
                    {
                        if (isCreated)
                        {
                            var rows = new List<ClientMsa>();

                            foreach (var file in files)
                            {
                                var storedPath = await fileStorage.SaveAsync(MsaFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                // Typed overload: the request may be a derived form model.
                                var msa = mapper.Map<ClientMsaRequestDto, ClientMsa>(request);

                                msa.ClientName = clientName;
                                msa.MsaName = file.FileName;
                                msa.MsaPath = storedPath;
                                msa.Active = 1;
                                msa.CreatedById = userId;
                                msa.CreatedByName = userName;
                                msa.CreatedDate = DateTime.Now;

                                await repository.AddClientMsaAsync(msa, ct);
                                rows.Add(msa);
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            msaIds = rows.Select(r => r.MsaId).ToList();

                            logger.LogInformation("STEP:[2] | {Operation} | MSA rows created. Count: {Count}", operationName, msaIds.Count);
                        }
                        else
                        {
                            var msa = await repository.GetTrackedClientMsaByIdAsync(MsaId, request.ClientId, activeOnly: false, ct);

                            if (msa is null)
                            {
                                return new ClientMsaSaveResponseDto();
                            }

                            mapper.Map(request, msa);

                            msa.ClientName = clientName;
                            msa.UpdatedById = userId;
                            msa.UpdatedByName = userName;
                            msa.UpdatedDate = DateTime.Now;

                            var file = files.FirstOrDefault();

                            if (file is not null)
                            {
                                var storedPath = await fileStorage.SaveAsync(MsaFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                oldPath = msa.MsaPath;
                                msa.MsaName = file.FileName;
                                msa.MsaPath = storedPath;
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            msaIds.Add(msa.MsaId);

                            logger.LogInformation("STEP:[2] | {Operation} | MSA updated. MsaId: {MsaId}", operationName, msa.MsaId);
                        }
                    }
                    catch
                    {
                        // Don't leave orphan files if the DB save failed.
                        foreach (var path in savedPaths)
                        {
                            fileStorage.Delete(path);
                        }
                        throw;
                    }

                    // Replaced file is removed only after the new one is committed.
                    if (oldPath is not null)
                    {
                        fileStorage.Delete(oldPath);
                    }

                    return new ClientMsaSaveResponseDto { MsaIds = msaIds, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.MsaIds.Count == 0)
                    {
                        return ServiceResultInfo<ClientMsaSaveResponseDto>
                            .ErrorResult("Client or MSA not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientMsaSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "MSA added successfully." : "MSA updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { MsaId, request.ClientId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientMsaResponseDto>> GetClientMsaByIdAsync(int msaId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientMsaResponseDto>(
                dbCall: ct => (repository.GetClientMsaByIdAsync(msaId, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientMsaResponseDto>
                            .ErrorResult("MSA not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientMsaResponseDto>
                        .SuccessResult("MSA retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientMsaByIdAsync),
                logContext: new { MsaId = msaId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientMsaResponseDto>>> GetClientMsaByClientIdAsync(int clientId, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientMsasAsync(clientId, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ClientMsaResponseDto>>
                    .SuccessResult("MSAs retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetClientMsaByClientIdAsync),
                logContext: new { ClientId = clientId, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientMsaDeleteResponseDto>> ClientMsaDeleteAsync(int msaId, int clientId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientMsaDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var msa = await repository.GetTrackedClientMsaByIdAsync(msaId, clientId, activeOnly: true, ct);

                    if (msa is null)
                    {
                        return new ClientMsaDeleteResponseDto { MsaId = 0 };
                    }

                    // Soft delete: the row and the PDF are kept.
                    msa.Active = 0;
                    msa.UpdatedById = userId;
                    msa.UpdatedByName = userName.Trim();
                    msa.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | MSA deactivated. MsaId: {MsaId}, AffectedRows: {AffectedRows}",
                        operationName, msa.MsaId, affectedRows);

                    return new ClientMsaDeleteResponseDto { MsaId = msa.MsaId };
                },
                resultHandler: data =>
                {
                    if (data.MsaId <= 0)
                    {
                        return ServiceResultInfo<ClientMsaDeleteResponseDto>
                            .ErrorResult("MSA not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientMsaDeleteResponseDto>
                        .SuccessResult("MSA deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { MsaId = msaId, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientOtherDocSaveResponseDto>> ClientOtherDocUpsertAsync(ClientOtherDocRequestDto request, IReadOnlyList<ClientFileDto> files, int OdsId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            string OtherDocsFolder = "OtherDocs_PDF";

            const string operationName = nameof(ClientOtherDocUpsertAsync);

            bool isCreated = OdsId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. OdsId: {OdsId}, ClientId: {ClientId}, Files: {FileCount}, IsCreated: {IsCreated}",
                operationName, OdsId, request.ClientId, files.Count, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var clientName = await repository.GetClientNameAsync(request.ClientId, ct);

                    if (clientName is null)
                    {
                        return new ClientOtherDocSaveResponseDto();
                    }

                    var savedPaths = new List<string>();
                    string? oldPath = null;
                    var odsIds = new List<int>();

                    try
                    {
                        if (isCreated)
                        {
                            var rows = new List<ClientOtherDoc>();

                            foreach (var file in files)
                            {
                                var storedPath = await fileStorage.SaveAsync(OtherDocsFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                // Typed overload: the request may be a derived form model.
                                var doc = mapper.Map<ClientOtherDocRequestDto, ClientOtherDoc>(request);

                                doc.ClientName = clientName;
                                doc.OtherDocsName = file.FileName;
                                doc.OtherDocsPath = storedPath;
                                doc.Active = 1;
                                doc.CreatedById = userId;
                                doc.CreatedByName = userName;
                                doc.CreatedDate = DateTime.Now;

                                await repository.AddClientOtherDocAsync(doc, ct);
                                rows.Add(doc);
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            odsIds = rows.Select(r => r.OdsId).ToList();

                            logger.LogInformation("STEP:[2] | {Operation} | Other document rows created. Count: {Count}", operationName, odsIds.Count);
                        }
                        else
                        {
                            var doc = await repository.GetTrackedClientOtherDocByIdAsync(OdsId, request.ClientId, activeOnly: false, ct);

                            if (doc is null)
                            {
                                return new ClientOtherDocSaveResponseDto();
                            }

                            mapper.Map(request, doc);

                            doc.ClientName = clientName;
                            doc.UpdatedById = userId;
                            doc.UpdatedByName = userName;
                            doc.UpdatedDate = DateTime.Now;

                            var file = files.FirstOrDefault();

                            if (file is not null)
                            {
                                var storedPath = await fileStorage.SaveAsync(OtherDocsFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                oldPath = doc.OtherDocsPath;
                                doc.OtherDocsName = file.FileName;
                                doc.OtherDocsPath = storedPath;
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            odsIds.Add(doc.OdsId);

                            logger.LogInformation("STEP:[2] | {Operation} | Other document updated. OdsId: {OdsId}", operationName, doc.OdsId);
                        }
                    }
                    catch
                    {
                        // Don't leave orphan files if the DB save failed.
                        foreach (var path in savedPaths)
                        {
                            fileStorage.Delete(path);
                        }
                        throw;
                    }

                    // Replaced file is removed only after the new one is committed.
                    if (oldPath is not null)
                    {
                        fileStorage.Delete(oldPath);
                    }

                    return new ClientOtherDocSaveResponseDto { OdsIds = odsIds, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.OdsIds.Count == 0)
                    {
                        return ServiceResultInfo<ClientOtherDocSaveResponseDto>
                            .ErrorResult("Client or document not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientOtherDocSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Other document added successfully." : "Other document updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { OdsId, request.ClientId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientOtherDocResponseDto>> GetClientOtherDocByIdAsync(int odsId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientOtherDocResponseDto>(
                dbCall: ct => (repository.GetClientOtherDocByIdAsync(odsId, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientOtherDocResponseDto>
                            .ErrorResult("Other document not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientOtherDocResponseDto>
                        .SuccessResult("Other document retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientOtherDocByIdAsync),
                logContext: new { OdsId = odsId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientOtherDocResponseDto>>> GetClientOtherDocByClientIdAsync(int clientId, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientOtherDocsAsync(clientId, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ClientOtherDocResponseDto>>
                    .SuccessResult("Other documents retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetClientOtherDocByClientIdAsync),
                logContext: new { ClientId = clientId, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientOtherDocDeleteResponseDto>> ClientOtherDocDeleteAsync(int odsId, int clientId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientOtherDocDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var doc = await repository.GetTrackedClientOtherDocByIdAsync(odsId, clientId, activeOnly: true, ct);

                    if (doc is null)
                    {
                        return new ClientOtherDocDeleteResponseDto { OdsId = 0 };
                    }

                    // Soft delete: the row and the file are kept.
                    doc.Active = 0;
                    doc.UpdatedById = userId;
                    doc.UpdatedByName = userName.Trim();
                    doc.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | Other document deactivated. OdsId: {OdsId}, AffectedRows: {AffectedRows}",
                        operationName, doc.OdsId, affectedRows);

                    return new ClientOtherDocDeleteResponseDto { OdsId = doc.OdsId };
                },
                resultHandler: data =>
                {
                    if (data.OdsId <= 0)
                    {
                        return ServiceResultInfo<ClientOtherDocDeleteResponseDto>
                            .ErrorResult("Other document not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientOtherDocDeleteResponseDto>
                        .SuccessResult("Other document deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { OdsId = odsId, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientFileStreamDto>> GetClientSowFileAsync(int sowId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientFileStreamDto>(
                dbCall: async ct =>
                {
                    var sow = await repository.GetClientSowByIdAsync(sowId, ct);

                    if (sow?.SowPath is null)
                    {
                        return null!;
                    }

                    var stream = fileStorage.OpenRead(sow.SowPath);

                    if (stream is null)
                    {
                        return null!;
                    }

                    return new ClientFileStreamDto
                    {
                        Content = stream,
                        FileName = sow.SowName ?? $"SOW_{sow.SowId}.pdf"
                    };
                },
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientFileStreamDto>
                            .ErrorResult("SOW file not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientFileStreamDto>
                        .SuccessResult("SOW file retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientSowFileAsync),
                logContext: new { SowId = sowId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientFileStreamDto>> GetClientMsaFileAsync(int msaId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientFileStreamDto>(
                dbCall: async ct =>
                {
                    var msa = await repository.GetClientMsaByIdAsync(msaId, ct);

                    if (msa?.MsaPath is null)
                    {
                        return null!;
                    }

                    var stream = fileStorage.OpenRead(msa.MsaPath);

                    if (stream is null)
                    {
                        return null!;
                    }

                    return new ClientFileStreamDto
                    {
                        Content = stream,
                        FileName = msa.MsaName ?? $"MSA_{msa.MsaId}.pdf"
                    };
                },
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientFileStreamDto>
                            .ErrorResult("MSA file not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientFileStreamDto>
                        .SuccessResult("MSA file retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientMsaFileAsync),
                logContext: new { MsaId = msaId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientFileStreamDto>> GetClientOtherDocFileAsync(int odsId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientFileStreamDto>(
                dbCall: async ct =>
                {
                    var doc = await repository.GetClientOtherDocByIdAsync(odsId, ct);

                    if (doc?.OtherDocsPath is null)
                    {
                        return null!;
                    }

                    var stream = fileStorage.OpenRead(doc.OtherDocsPath);

                    if (stream is null)
                    {
                        return null!;
                    }

                    return new ClientFileStreamDto
                    {
                        Content = stream,
                        FileName = doc.OtherDocsName ?? $"OtherDoc_{doc.OdsId}.pdf"
                    };
                },
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientFileStreamDto>
                            .ErrorResult("Other document file not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientFileStreamDto>
                        .SuccessResult("Other document file retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientOtherDocFileAsync),
                logContext: new { OdsId = odsId },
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

        public async Task<ServiceResultInfo<ClientSopSaveResponseDto>> ClientSopUpsertAsync(
    ClientSopRequestDto request,
    IReadOnlyList<ClientFileDto> files,
    int sopId,
    int userId,
    string userName,
    CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientSopUpsertAsync);

            string sopFolder = "SOP_PDF";

            bool isCreated = sopId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. SopId: {SopId}, ClientId: {ClientId}, Files: {FileCount}, IsCreated: {IsCreated}",
                operationName, sopId, request.ClientId, files.Count, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var clientName = await repository.GetClientNameAsync(
                        request.ClientId, ct);

                    if (clientName is null)
                    {
                        return new ClientSopSaveResponseDto();
                    }

                    var savedPaths = new List<string>();
                    string? oldPath = null;

                    var sopIds = new List<int>();

                    try
                    {
                        if (isCreated)
                        {
                            if (files.Count == 0)
                            {
                                return new ClientSopSaveResponseDto();
                            }

                            var rows = new List<ClientSop>();

                            foreach (var file in files)
                            {
                                var storedPath = await fileStorage.SaveAsync(
                                    sopFolder,
                                    $"{Guid.NewGuid():N}.pdf",
                                    file.Content,
                                    ct);

                                savedPaths.Add(storedPath);

                                var sop = mapper.Map<ClientSop>(request);

                                sop.ClientName = clientName;

                                sop.SopName = file.FileName;
                                sop.SopPath = storedPath;

                                sop.Active = 1;

                                sop.CreatedById = userId;
                                sop.CreatedByName = userName;
                                sop.CreatedDate = DateTime.Now;

                                await repository.AddClientSopAsync(sop, ct);

                                rows.Add(sop);
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            sopIds = rows.Select(x => x.SopId).ToList();

                            logger.LogInformation(
                                "STEP:[2] | {Operation} | SOP rows created. Count: {Count}",
                                operationName, sopIds.Count);
                        }
                        else
                        {
                            var sop = await repository.GetTrackedClientSopByIdAsync(
                                sopId,
                                request.ClientId,
                                request.ActivityId,
                                activeOnly: false,
                                ct);

                            if (sop is null)
                            {
                                return new ClientSopSaveResponseDto();
                            }

                            mapper.Map(request, sop);

                            sop.ClientName = clientName;

                            sop.UpdatedById = userId;
                            sop.UpdatedByName = userName;
                            sop.UpdatedDate = DateTime.Now;

                            var file = files.FirstOrDefault();

                            if (file is not null)
                            {
                                var storedPath = await fileStorage.SaveAsync(
                                    sopFolder,
                                    $"{Guid.NewGuid():N}.pdf",
                                    file.Content,
                                    ct);

                                savedPaths.Add(storedPath);

                                oldPath = sop.SopPath;

                                sop.SopName = file.FileName;
                                sop.SopPath = storedPath;
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            sopIds.Add(sop.SopId);

                            logger.LogInformation(
                                "STEP:[2] | {Operation} | SOP updated. SopId: {SopId}",
                                operationName, sop.SopId);
                        }
                    }
                    catch
                    {
                        // Remove newly saved files if database operation fails.
                        foreach (var path in savedPaths)
                        {
                            fileStorage.Delete(path);
                        }

                        throw;
                    }

                    // Delete old file only after successful database commit.
                    if (oldPath is not null)
                    {
                        fileStorage.Delete(oldPath);
                    }

                    return new ClientSopSaveResponseDto
                    {
                        SopIds = sopIds,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    if (data.SopIds.Count == 0)
                    {
                        return ServiceResultInfo<ClientSopSaveResponseDto>
                            .ErrorResult(
                                "Client or SOP not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSopSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated
                                ? "SOP added successfully."
                                : "SOP updated successfully.",
                            data,
                            data.IsCreated
                                ? HttpStatusCode.Created
                                : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { SopId = sopId, request.ClientId },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<ClientSopResponseDto>> GetClientSopByIdAsync(
    int sopId,
    CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientSopResponseDto>(
                dbCall: ct => repository.GetClientSopByIdAsync(sopId, ct)!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientSopResponseDto>
                            .ErrorResult(
                                "SOP not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSopResponseDto>
                        .SuccessResult(
                            "SOP retrieved successfully.",
                            data);
                },
                logger: logger,
                operationName: nameof(GetClientSopByIdAsync),
                logContext: new { SopId = sopId },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<List<ClientSopResponseDto>>> GetClientSopByClientIdAsync(
    int clientId,
    bool includeInactive = false,
    CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientSopsAsync(
                    clientId, includeInactive, ct),
                resultHandler: data =>
                    ServiceResultInfo<List<ClientSopResponseDto>>
                        .SuccessResult(
                            "SOPs retrieved successfully.",
                            data),
                logger: logger,
                operationName: nameof(GetClientSopByClientIdAsync),
                logContext: new
                {
                    ClientId = clientId,
                    IncludeInactive = includeInactive
                },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<ClientSopDeleteResponseDto>> ClientSopDeleteAsync(
    int sopId,
    int clientId,
    int userId,
    string userName,
    CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientSopDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var sop = await repository.GetTrackedClientSopByIdAsync(
                        sopId,
                        clientId,
                        activityId: null,
                        activeOnly: true,
                        ct);

                    if (sop is null)
                    {
                        return new ClientSopDeleteResponseDto
                        {
                            SopId = 0
                        };
                    }

                    // Soft delete. Keep the physical PDF.
                    sop.Active = 0;

                    sop.UpdatedById = userId;
                    sop.UpdatedByName = userName.Trim();
                    sop.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | SOP deactivated. SopId: {SopId}, AffectedRows: {AffectedRows}",
                        operationName, sop.SopId, affectedRows);

                    return new ClientSopDeleteResponseDto
                    {
                        SopId = sop.SopId
                    };
                },
                resultHandler: data =>
                {
                    if (data.SopId <= 0)
                    {
                        return ServiceResultInfo<ClientSopDeleteResponseDto>
                            .ErrorResult(
                                "SOP not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSopDeleteResponseDto>
                        .SuccessResult(
                            "SOP deleted successfully.",
                            data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { SopId = sopId, ClientId = clientId },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<ClientFileStreamDto>> GetClientSopFileAsync(
    int sopId,
    CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientFileStreamDto>(
                dbCall: async ct =>
                {
                    var sop = await repository.GetClientSopByIdAsync(sopId, ct);

                    if (sop?.SopPath is null)
                    {
                        return null!;
                    }

                    var stream = fileStorage.OpenRead(sop.SopPath);

                    if (stream is null)
                    {
                        return null!;
                    }

                    return new ClientFileStreamDto
                    {
                        Content = stream,
                        FileName = sop.SopName ?? $"SOP_{sop.SopId}.pdf"
                    };
                },
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientFileStreamDto>
                            .ErrorResult(
                                "SOP file not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientFileStreamDto>
                        .SuccessResult(
                            "SOP file retrieved successfully.",
                            data);
                },
                logger: logger,
                operationName: nameof(GetClientSopFileAsync),
                logContext: new { SopId = sopId },
                cancellationToken: cancellationToken);
        }


    }
}
