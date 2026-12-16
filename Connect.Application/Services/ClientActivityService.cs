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
    public class ClientActivityService(IClientActivityRepository repository, IUnitOfWork unitOfWork, ILogger<ClientActivityService> logger, IMapper mapper, IClientService clientService) : IClientActivityService
    {
        public async Task<ServiceResultInfo<ClientActivitySaveResponseDto>> ClientActivityUpsertAsync(ClientActivityRequestDto request, int ClientId, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientActivityUpsertAsync);

            bool isCreated = request.Aid == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. Aid: {Aid}, ClientId: {ClientId}, IsCreated: {IsCreated}",
                operationName, request.Aid, ClientId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    // Duplicate activity validation
                    bool isDuplicate = await repository.IsDuplicateActivityAsync(
                        ClientId,
                        request.ProcessId,
                        request.SubProcessId,
                        request.ActivityName ?? string.Empty,
                        request.Aid,
                        ct);

                    if (isDuplicate)
                    {
                        return new ClientActivitySaveResponseDto
                        {
                            Aid = -1,
                            IsCreated = false
                        };
                    }

                    ActivityMaster? activity;

                    if (isCreated)
                    {
                        activity = mapper.Map<ActivityMaster>(request);
                        activity.ClientId = ClientId;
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
                        activity = await repository.GetTrackedClientActivityByIdAsync(request.Aid, ClientId, activeOnly: false, ct);

                        if (activity is null)
                        {
                            return new ClientActivitySaveResponseDto { Aid = 0, IsCreated = false };
                        }

                        mapper.Map(request, activity);
                        activity.ClientId = ClientId;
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
                    if (data.Aid == -1)
                    {
                        return ServiceResultInfo<ClientActivitySaveResponseDto>
                            .ErrorResult(
                                "An activity with the same name already exists under this Process and Sub-Process.",
                                HttpStatusCode.Conflict);
                    }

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
                logContext: new { request.Aid, ClientId, IsCreated = isCreated },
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

            logger.LogInformation("STEP:[1] | {Operation} | Activity deletion requested. ActivityId: {ActivityId}, ClientId: {ClientId}", operationName, aid, clientId);

            var result = await clientService.DeleteAsync(aid, userId, "ACTIVITY", cancellationToken);

            if (!result.Success)
            {
                return ServiceResultInfo<ClientActivityDeleteResponseDto>
                    .ErrorResult(result.Message, result.StatusCode);
            }

            return ServiceResultInfo<ClientActivityDeleteResponseDto>
                .SuccessResult(
                    "Activity and related records deleted successfully.",
                    new ClientActivityDeleteResponseDto
                    {
                        Aid = aid
                    });
        }
        public async Task<ServiceResultInfo<PagedResponseDto<ClientActivityResponseDto>>> GetActivityGridAsync(int clientId, int? processId, int? subProcessId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active,CancellationToken cancellationToken = default)
        {
            if (clientId <= 0)
            {
                return ServiceResultInfo<PagedResponseDto<ClientActivityResponseDto>>
                    .ErrorResult("Invalid Client ID.", HttpStatusCode.BadRequest);
            }

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 1000);
            sortDirection = string.Equals(sortDirection, "DESC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<PagedResponseDto<ClientActivityResponseDto>>(
                dbCall: ct => repository.GetActivityGridAsync(
                    clientId, processId, subProcessId, page, pageSize, search, sortBy, sortDirection, active, ct),
                resultHandler: data => ServiceResultInfo<PagedResponseDto<ClientActivityResponseDto>>
                    .SuccessResult("Activities retrieved successfully.", data, HttpStatusCode.OK),
                logger: logger,
                operationName: nameof(GetActivityGridAsync),
                logContext: new { ClientId = clientId, processId, subProcessId, page, pageSize, search, sortBy, sortDirection, active },
                cancellationToken: cancellationToken);
        }
    }
}
