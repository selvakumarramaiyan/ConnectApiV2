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
    public class ClientProcessManagerService(IClientProcessManagerRepository repository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<ClientProcessManagerService> logger, IClientService clientService, IClientCompiledService clientCompiledService, IUserService userService, ITemplateRenderer templateRenderer, ICommunicationFactory communicationFactory , IUserClientAssignService userClientAssignService) : IClientProcessManagerService
    {

        public async Task<ServiceResultInfo<List<ClientProcessManagerResponseDto>>> GetAllAsync(int? clientId, int? processId, int? managerUserId, int? userId, bool? active, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var records = await repository.GetAllAsync(
                        clientId, processId, managerUserId, userId, active, ct);

                    if (records.Count == 0)
                        return records;

                    // STEP 1: Fetch clients
                    var clientsResult = await clientService.GetAllAsync(ct);
                    var clients = clientsResult.Data ?? [];

                    // STEP 2: Fetch users
                    var usersResult = await userService.GetAllAsync(ct);
                    var users = usersResult.Data ?? [];

                    // STEP 3: Fetch processes sequentially
                    var processes = new List<ClientProcessResponseDto>();

                    foreach (var currentClientId in records
                        .Select(x => x.ClientId)
                        .Distinct())
                    {
                        var processResult =
                            await clientCompiledService.GetClientCompiledByClientIdAsync(
                                currentClientId, false, ct);

                        if (processResult.Data != null)
                            processes.AddRange(processResult.Data);
                    }

                    // STEP 4: Create lookup dictionaries
                    var clientLookup = clients
                        .GroupBy(x => x.ClientId)
                        .ToDictionary(g => g.Key, g => g.First().ClientName);

                    var userLookup = users
                        .GroupBy(x => x.User_ID)
                        .ToDictionary(g => g.Key, g => g.First().FullName);

                    var processLookup = processes
                        .GroupBy(x => x.CompiledId)
                        .ToDictionary(g => g.Key, g => g.First().Process);

                    // STEP 5: Populate names
                    foreach (var item in records)
                    {
                        item.ClientName = clientLookup.GetValueOrDefault(item.ClientId);
                        item.ProcessName = processLookup.GetValueOrDefault(item.ProcessId);
                        item.ManagerName = userLookup.GetValueOrDefault(item.ManagerUserId);
                        item.UserName = userLookup.GetValueOrDefault(item.UserId);
                    }

                    return records;
                },
                resultHandler: data =>
                    ServiceResultInfo<List<ClientProcessManagerResponseDto>>
                        .SuccessResult("Records retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetAllAsync),
                logContext: new { clientId, processId, managerUserId, userId, active },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientProcessManagerResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientProcessManagerResponseDto>(
                dbCall: ct => (repository.GetByIdAsync(id, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientProcessManagerResponseDto>
                            .ErrorResult("Record not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientProcessManagerResponseDto>
                        .SuccessResult("Record retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetByIdAsync),
                logContext: new { Id = id },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientProcessManagerSaveResponseDto>> UpsertAsync(ClientProcessManagerRequestDto request,int actorUserId, string actorUsername, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

            bool isCreated = request.Id == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. Id: {Id}, IsCreated: {IsCreated}, ClientId: {ClientId}, ProcessId: {ProcessId}",
                operationName, request.Id, isCreated, request.ClientId, request.ProcessId);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    // STEP 1: Validate duplicate mapping.
                    if (await repository.ExistsAsync(
                            request.ClientId,
                            request.ProcessId,
                            request.ManagerUserId,
                            request.UserId,
                            isCreated ? null : request.Id,
                            ct))
                    {
                        return new ClientProcessManagerSaveResponseDto
                        {
                            IsDuplicate = true
                        };
                    }

                    ClientProcessManager? entity;
                    int? oldManagerUserId = null;
                    bool managerChanged = false;

                    // STEP 2: Get existing record or prepare new record.
                    if (isCreated)
                    {
                        entity = mapper.Map<ClientProcessManager>(request);

                        entity.Active = 1;
                        entity.CreatedById = actorUserId;
                        entity.CreatedOn = DateTime.Now;
                    }
                    else
                    {
                        entity = await repository.GetTrackedByIdAsync(
                            request.Id,
                            activeOnly: true,
                            ct);

                        if (entity is null)
                        {
                            return new ClientProcessManagerSaveResponseDto
                            {
                                Id = 0
                            };
                        }

                        oldManagerUserId = entity.ManagerUserId;

                        managerChanged =
                            oldManagerUserId != request.ManagerUserId;

                        mapper.Map(request, entity);

                        entity.ModifiedById = actorUserId;
                        entity.ModifiedOn = DateTime.Now;
                    }

                    // STEP 3: Ensure user is assigned to the incoming client.
                    await EnsureUserClientAssignmentAsync(
                        request.UserId,
                        request.ClientId,
                        actorUsername,
                        ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | User client assignment verified. UserId: {UserId}, ClientId: {ClientId}",
                        operationName,
                        request.UserId,
                        request.ClientId);

                    // STEP 4: Add mapping if new.
                    if (isCreated)
                    {
                        await repository.AddAsync(entity, ct);
                    }

                    // STEP 5: Save Client Process Manager mapping.
                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[4] | {Operation} | Save completed. Id: {Id}, AffectedRows: {AffectedRows}",
                        operationName,
                        entity.Id,
                        affectedRows);

                    // STEP 6: Send email notifications.
                    if (affectedRows > 0)
                    {
                        if (isCreated)
                        {
                            await SendNewAssignmentNotificationsAsync(
                                entity.ClientId,
                                entity.ProcessId,
                                entity.ManagerUserId,
                                entity.UserId,
                                ct);
                        }
                        else if (managerChanged && oldManagerUserId.HasValue)
                        {
                            await SendManagerChangeNotificationsAsync(
                                entity.ClientId,
                                entity.ProcessId,
                                entity.ManagerUserId,
                                entity.UserId,
                                oldManagerUserId.Value,
                                ct);
                        }
                    }

                    return new ClientProcessManagerSaveResponseDto
                    {
                        Id = entity.Id,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    if (data.IsDuplicate)
                    {
                        return ServiceResultInfo<ClientProcessManagerSaveResponseDto>
                            .ErrorResult(
                                "This mapping already exists.",
                                HttpStatusCode.Conflict);
                    }

                    if (data.Id <= 0)
                    {
                        return ServiceResultInfo<ClientProcessManagerSaveResponseDto>
                            .ErrorResult(
                                "Record not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientProcessManagerSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated
                                ? "Record created successfully."
                                : "Record updated successfully.",
                            data,
                            data.IsCreated
                                ? HttpStatusCode.Created
                                : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new
                {
                    request.Id,
                    IsCreated = isCreated,
                    request.ClientId,
                    request.ProcessId,
                    request.ManagerUserId,
                    request.UserId
                },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientProcessManagerDeleteResponseDto>> DeleteAsync(int id, int actorUserId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var entity = await repository.GetTrackedByIdAsync(id, activeOnly: true, ct);

                    if (entity is null)
                    {
                        return new ClientProcessManagerDeleteResponseDto { Id = 0 };
                    }

                    // Soft delete
                    entity.Active = 0;
                    entity.ModifiedById = actorUserId;
                    entity.ModifiedOn = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | Record deactivated. Id: {Id}, AffectedRows: {AffectedRows}",
                        operationName, entity.Id, affectedRows);

                    return new ClientProcessManagerDeleteResponseDto { Id = entity.Id };
                },
                resultHandler: data =>
                {
                    if (data.Id <= 0)
                    {
                        return ServiceResultInfo<ClientProcessManagerDeleteResponseDto>
                            .ErrorResult("Record not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientProcessManagerDeleteResponseDto>
                        .SuccessResult("Record deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { Id = id },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<PagedResponseDto<ClientProcessManagerResponseDto>>> GetGridAsync(int? clientId, int? processId, int? managerUserId, int? userId,int page, int pageSize, string? search, string? sortBy,string? sortDirection, bool? active, CancellationToken cancellationToken = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 1000);
            sortDirection = string.Equals(sortDirection, "ASC", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<PagedResponseDto<ClientProcessManagerResponseDto>>(
                dbCall: ct => repository.GetGridAsync(clientId, processId, managerUserId, userId, page, pageSize,search, sortBy, sortDirection, active, ct),
                resultHandler: data => ServiceResultInfo<PagedResponseDto<ClientProcessManagerResponseDto>>
                    .SuccessResult("Records retrieved successfully.", data, HttpStatusCode.OK),
                logger: logger,
                operationName: nameof(GetGridAsync),
                logContext: new { clientId, processId, managerUserId, userId, page, pageSize, search, sortBy, sortDirection, active },
                cancellationToken: cancellationToken);
        }


        //Helper Methods
        private async Task EnsureUserClientAssignmentAsync(int userId,int clientId,string actorUsername,CancellationToken ct)
        {
            // STEP 1: Get active client assignments for the user.
            var assignmentResult = await userClientAssignService.GetAllAsync(userId,null,true,ct);

            if (assignmentResult.Data is null)
            {
                throw new InvalidOperationException(
                    "Unable to retrieve the user's client assignments.");
            }

            var assignment = assignmentResult.Data
                .FirstOrDefault(x => x.UserId == userId && x.Active);

            // STEP 2: No existing assignment - create a new one.
            if (assignment is null)
            {
                var createRequest = new UserClientsAssignRequestDto
                {
                    Id = 0,
                    UserId = userId,
                    ClientId = clientId.ToString()
                };

                var createResult = await userClientAssignService.UpsertAsync(
                    createRequest,
                    actorUsername,
                    ct);

                if (createResult.Data is null || createResult.Data.Id <= 0)
                {
                    throw new InvalidOperationException(
                        "Unable to create the user's client assignment.");
                }

                logger.LogInformation(
                    "UserClientAssign | New assignment created. UserId: {UserId}, ClientId: {ClientId}",
                    userId,
                    clientId);

                return;
            }

            // STEP 3: Parse existing comma-separated Client IDs.
            var existingClientIds = new List<int>();
            var clientIdSet = new HashSet<int>();

            foreach (var value in (assignment.ClientId ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (!int.TryParse(value, out var existingClientId) ||
                    existingClientId <= 0)
                {
                    throw new InvalidOperationException(
                        $"Invalid ClientId found in UserClientAssign for UserId: {userId}.");
                }

                if (clientIdSet.Add(existingClientId))
                {
                    existingClientIds.Add(existingClientId);
                }
            }

            // STEP 4: Client already assigned - continue.
            if (clientIdSet.Contains(clientId))
            {
                logger.LogInformation(
                    "UserClientAssign | Client already assigned. UserId: {UserId}, ClientId: {ClientId}",
                    userId,
                    clientId);

                return;
            }

            // STEP 5: Append new Client ID without removing existing IDs.
            existingClientIds.Add(clientId);

            var updatedClientIds = string.Join(",", existingClientIds);

            var updateRequest = new UserClientsAssignRequestDto
            {
                Id = assignment.Id,
                UserId = userId,
                ClientId = updatedClientIds
            };

            var updateResult = await userClientAssignService.UpsertAsync(
                updateRequest,
                actorUsername,
                ct);

            if (updateResult.Data is null || updateResult.Data.Id <= 0)
            {
                throw new InvalidOperationException(
                    "Unable to update the user's client assignment.");
            }

            logger.LogInformation(
                "UserClientAssign | Client added to existing assignment. UserId: {UserId}, ClientIds: {ClientIds}",
                userId,
                updatedClientIds);
        }
        private async Task SendNewAssignmentNotificationsAsync(int clientId,int processId,int managerUserId,int userId,CancellationToken ct)
        {
            await SendAssignmentNotificationsAsync(clientId,processId,managerUserId,userId,isManagerChanged: false,ct);
        }
        private async Task SendManagerChangeNotificationsAsync( int clientId, int processId, int newManagerUserId, int userId,  int oldManagerUserId, CancellationToken ct)
        {
            await SendAssignmentNotificationsAsync(clientId,processId,newManagerUserId,userId,isManagerChanged: true,ct);
        }
        private async Task SendAssignmentNotificationsAsync(int clientId,int processId,int managerUserId,int userId,bool isManagerChanged,CancellationToken ct)
        {
            try
            {
                var usersResult = await userService.GetAllAsync(ct);
                var clientsResult = await clientService.GetAllAsync(ct);

                var users = usersResult.Data ?? [];
                var clients = clientsResult.Data ?? [];

                var user = users.FirstOrDefault(x => x.User_ID == userId);
                var manager = users.FirstOrDefault(x => x.User_ID == managerUserId);
                var client = clients.FirstOrDefault(x => x.ClientId == clientId);

                if (user is null || manager is null || client is null)
                {
                    logger.LogWarning(
                        "AssignmentEmail | Required user, manager or client details not found. ClientId: {ClientId}, UserId: {UserId}, ManagerId: {ManagerId}",
                        clientId, userId, managerUserId);

                    return;
                }

                var processResult =
                    await clientCompiledService.GetClientCompiledByClientIdAsync(
                        clientId, false, ct);

                var process = processResult.Data?
                    .FirstOrDefault(x => x.CompiledId == processId);

                if (process is null)
                {
                    logger.LogWarning(
                        "AssignmentEmail | Process not found. ProcessId: {ProcessId}",
                        processId);

                    return;
                }

                var userName = user.FullName ?? "User";
                var managerName = manager.FullName ?? "Manager";

                // Email 1: Assigned User
                var userTemplate = isManagerChanged
                    ? "ClientProcessManagerChangedUser.html"
                    : "ClientProcessAssignedUser.html";

                var userSubject = isManagerChanged
                    ? "Your Reporting Manager Has Been Updated - Connect"
                    : "New Client Process Assigned - Connect";

                var userValues = new Dictionary<string, string?>
                {
                    ["UserName"] = userName,
                    ["ClientName"] = client.ClientName,
                    ["ProcessName"] = process.Process,
                    ["ManagerName"] = managerName
                };

                await SendAssignmentEmailAsync(
                    user.Email,
                   //"karthikeyanb@cognethro.com",
                    userSubject,
                    userTemplate,
                    userValues,
                    ct);

                // Email 2: New Reporting Manager
                var managerValues = new Dictionary<string, string?>
                {
                    ["ManagerName"] = managerName,
                    ["ClientName"] = client.ClientName,
                    ["ProcessName"] = process.Process,
                    ["UserName"] = userName
                };

                await SendAssignmentEmailAsync(
                    manager.Email,
                    //"karthikeyanb@cognethro.com",
                    "New User Assigned to Your Client Process - Connect",
                    "ClientProcessAssignedManager.html",
                    managerValues,
                    ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(
                    ex,
                    "AssignmentEmail | Notification processing failed. ClientId: {ClientId}, UserId: {UserId}",
                    clientId,
                    userId);
            }
        }
        private async Task<bool> SendAssignmentEmailAsync(string? email,string subject,string templateName,Dictionary<string, string?> values,CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                logger.LogWarning(
                    "AssignmentEmail | Skipped. Recipient email is missing. Template: {Template}",
                    templateName);

                return false;
            }

            try
            {
                var htmlBody = await templateRenderer.RenderAsync(
                    templateName,
                    values,
                    ct);

                await communicationFactory
                    .GetProvider(CommunicationChannel.Email)
                    .SendAsync(new CommunicationMessage
                    {
                        Recipient = email,
                        Subject = subject,
                        Body = htmlBody,
                        IsBodyHtml = true
                    }, ct);

                logger.LogInformation(
                    "AssignmentEmail | Email sent successfully. Template: {Template}",
                    templateName);

                return true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(
                    ex,
                    "AssignmentEmail | Email sending failed. Template: {Template}",
                    templateName);

                return false;
            }
        }

    }
}
