using AutoMapper;
using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Common;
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
    public class ClientCompiledService(IClientCompiledRepository repository, IUnitOfWork unitOfWork, ILogger<ClientCompiledService> logger, IMapper mapper, IClientService clientService) : IClientCompiledService
    {
        public async Task<ServiceResultInfo<ClientProcessSaveResponseDto>> ClientCompiledUpsertAsync(ClientProcessRequestDto request, int ClientId, int userID, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientCompiledUpsertAsync);

            bool isCreated = request.CompiledId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}, IsCreated: {IsCreated}",
                operationName, request.CompiledId, ClientId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    ClientCompiled? compiled;

                    var isDuplicate = await repository.ProcessExistsAsync(ClientId, request.Process, isCreated ? null : request.CompiledId, ct);

                    if (isDuplicate)
                    {
                        return new ClientProcessSaveResponseDto
                        {
                            CompiledId = -1,
                            IsCreated = false
                        };
                    }

                    if (isCreated)
                    {
                        compiled = mapper.Map<ClientCompiled>(request);
                        compiled.ClientId = ClientId;

                        compiled.Psid = await repository.GetNextClientCompiledPsidAsync(ct);
                        compiled.ProcessCreatedBy = userID;
                        compiled.ProcessCreatedDate = DateTime.Now;

                        await repository.AddClientCompiledAsync(compiled, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New process tracked. Psid: {Psid}", operationName, compiled.Psid);
                    }
                    else
                    {
                        compiled = await repository.GetTrackedClientCompiledByIdAsync(request.CompiledId, ClientId, activeOnly: false, ct);

                        if (compiled is null)
                        {
                            return new ClientProcessSaveResponseDto { CompiledId = 0, IsCreated = false };
                        }

                        mapper.Map(request, compiled);
                        compiled.ClientId = ClientId;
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
                    if (data.CompiledId == -1)
                    {
                        return ServiceResultInfo<ClientProcessSaveResponseDto>
                            .ErrorResult(
                                "A Process with this name already exists for this Client.",
                                HttpStatusCode.Conflict);
                    }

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
                logContext: new { request.CompiledId, ClientId, IsCreated = isCreated },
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
        public async Task<ServiceResultInfo<ClientSubProcessSaveResponseDto>> ClientCompiledSubProcessUpsertAsync(ClientSubProcessRequestDto request, int ClientId, int ActorUserId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientCompiledSubProcessUpsertAsync);

            bool isCreated = request.CompiledId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}, ParentId: {ParentId}, IsCreated: {IsCreated}",
                operationName, request.CompiledId, ClientId, request.ParentId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    ClientCompiled? compiled;
                    var isDuplicate = await repository.SubProcessExistsAsync(ClientId, request.ParentId, request.SubProcess, isCreated ? null : request.CompiledId, ct);

                    if (isDuplicate)
                    {
                        return new ClientSubProcessSaveResponseDto
                        {
                            CompiledId = -1,
                            IsCreated = false
                        };
                    }

                    if (isCreated)
                    {
                        compiled = mapper.Map<ClientCompiled>(request);
                        compiled.ClientId = ClientId;

                        compiled.SubprocessCreatedBy = ActorUserId;
                        compiled.SubprocessCreatedDate = DateTime.Now;

                        await repository.AddClientCompiledAsync(compiled, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New sub process tracked.", operationName);
                    }
                    else
                    {
                        compiled = await repository.GetTrackedClientCompiledByIdAsync(request.CompiledId, ClientId, activeOnly: false, ct);

                        if (compiled is null)
                        {
                            return new ClientSubProcessSaveResponseDto { CompiledId = 0, IsCreated = false };
                        }

                        mapper.Map(request, compiled);
                        compiled.ClientId = ClientId;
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
                    if (data.CompiledId == -1)
                    {
                        return ServiceResultInfo<ClientSubProcessSaveResponseDto>
                            .ErrorResult("Sub with this name already exists for this Client.", HttpStatusCode.Conflict);
                    }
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
                logContext: new { request.CompiledId, ClientId, request.ParentId, IsCreated = isCreated },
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
        public async Task<ServiceResultInfo<List<DropdownItemDto>>> GetUserAssignedProcessesAsync(int clientId, int actorUserId, CancellationToken cancellationToken = default)
        {
            const string operation = nameof(GetUserAssignedProcessesAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | ClientId: {ClientId}, UserId: {UserId}",
                operation, clientId, actorUserId);

            if (clientId <= 0 || actorUserId <= 0)
            {
                logger.LogWarning(
                    "STEP:[2] | {Operation} | Invalid ClientId or UserId.",
                    operation);

                return ServiceResultInfo<List<DropdownItemDto>>.ErrorResult(
                    "Invalid Client ID or User ID.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetUserAssignedProcessesAsync(
                    clientId,
                    actorUserId,
                    ct),

                resultHandler: data =>
                    ServiceResultInfo<List<DropdownItemDto>>.SuccessResult(
                        "User assigned processes retrieved successfully.",
                        data,
                        HttpStatusCode.OK),

                logger: logger,
                operationName: operation,
                logContext: new
                {
                    ClientId = clientId,
                    UserId = actorUserId
                },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientProcessDeleteResponseDto>> ClientCompiledDeleteAsync(int compiledId, int clientId, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientCompiledDeleteAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | Process deletion requested. CompiledId: {CompiledId}, ClientId: {ClientId}",
                operationName, compiledId, clientId);

            var result = await clientService.DeleteAsync(compiledId, userId, "PROCESS", cancellationToken);

            if (!result.Success)
            {
                return ServiceResultInfo<ClientProcessDeleteResponseDto>
                    .ErrorResult(result.Message, result.StatusCode);
            }

            return ServiceResultInfo<ClientProcessDeleteResponseDto>
                .SuccessResult(
                    "Process and related records deleted successfully.",
                    new ClientProcessDeleteResponseDto
                    {
                        CompiledId = compiledId
                    });
        }
        public async Task<ServiceResultInfo<ClientProcessDeleteResponseDto>> ClientSubProcessDeleteAsync(int compiledId, int clientId, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientSubProcessDeleteAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | Sub-Process deletion requested. CompiledId: {CompiledId}, ClientId: {ClientId}",
                operationName, compiledId, clientId);

            var result = await clientService.DeleteAsync(compiledId, userId, "SUBPROCESS", cancellationToken);

            if (!result.Success)
            {
                return ServiceResultInfo<ClientProcessDeleteResponseDto>
                    .ErrorResult(result.Message, result.StatusCode);
            }

            return ServiceResultInfo<ClientProcessDeleteResponseDto>
                .SuccessResult(
                    "Sub-Process and related records deleted successfully.",
                    new ClientProcessDeleteResponseDto
                    {
                        CompiledId = compiledId
                    });
        }
        public async Task<ServiceResultInfo<PagedResponseDto<ClientProcessResponseDto>>> GetProcessGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy,string? sortDirection, bool? active, CancellationToken cancellationToken = default)
        {
            if (clientId <= 0)
            {
                return ServiceResultInfo<PagedResponseDto<ClientProcessResponseDto>>
                    .ErrorResult("Invalid Client ID.", HttpStatusCode.BadRequest);
            }

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);
            sortDirection = string.Equals(sortDirection, "DESC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<PagedResponseDto<ClientProcessResponseDto>>(
                dbCall: ct => repository.GetProcessGridAsync(
                    clientId, page, pageSize, search, sortBy, sortDirection, active, ct),
                resultHandler: data => ServiceResultInfo<PagedResponseDto<ClientProcessResponseDto>>
                    .SuccessResult("Processes retrieved successfully.", data, HttpStatusCode.OK),
                logger: logger,
                operationName: nameof(GetProcessGridAsync),
                logContext: new { ClientId = clientId, page, pageSize, search, sortBy, sortDirection, active },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<PagedResponseDto<ClientSubProcessResponseDto>>> GetSubProcessGridAsync(int clientId, int? parentId, int page, int pageSize, string? search, string? sortBy,string? sortDirection, bool? active, CancellationToken cancellationToken = default)
        {
            if (clientId <= 0)
            {
                return ServiceResultInfo<PagedResponseDto<ClientSubProcessResponseDto>>
                    .ErrorResult("Invalid Client ID.", HttpStatusCode.BadRequest);
            }

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);
            sortDirection = string.Equals(sortDirection, "DESC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<PagedResponseDto<ClientSubProcessResponseDto>>(
                dbCall: ct => repository.GetSubProcessGridAsync(
                    clientId, parentId, page, pageSize, search, sortBy, sortDirection, active, ct),
                resultHandler: data => ServiceResultInfo<PagedResponseDto<ClientSubProcessResponseDto>>
                    .SuccessResult("Sub processes retrieved successfully.", data, HttpStatusCode.OK),
                logger: logger,
                operationName: nameof(GetSubProcessGridAsync),
                logContext: new { ClientId = clientId, parentId, page, pageSize, search, sortBy, sortDirection, active },
                cancellationToken: cancellationToken);
        }

    }
}
