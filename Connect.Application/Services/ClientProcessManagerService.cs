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
    public class ClientProcessManagerService( IClientProcessManagerRepository repository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<ClientProcessManagerService> logger) : IClientProcessManagerService
    {
        public async Task<ServiceResultInfo<List<ClientProcessManagerResponseDto>>> GetAllAsync(int? clientId, int? processId, int? managerUserId, int? userId, bool? active,CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetAllAsync(clientId, processId, managerUserId, userId, active, ct),
                resultHandler: data => ServiceResultInfo<List<ClientProcessManagerResponseDto>>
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
        public async Task<ServiceResultInfo<ClientProcessManagerSaveResponseDto>> UpsertAsync( ClientProcessManagerRequestDto request, int actorUserId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

            bool isCreated = request.Id == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. Id: {Id}, IsCreated: {IsCreated}, ClientId: {ClientId}, ProcessId: {ProcessId}",
                operationName, request.Id, isCreated, request.ClientId, request.ProcessId);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    if (await repository.ExistsAsync(
                            request.ClientId, request.ProcessId, request.ManagerUserId, request.UserId,
                            isCreated ? null : request.Id, ct))
                    {
                        return new ClientProcessManagerSaveResponseDto { IsDuplicate = true };
                    }

                    ClientProcessManager? entity;

                    if (isCreated)
                    {
                        entity = mapper.Map<ClientProcessManager>(request);
                        entity.Active = 1;
                        entity.CreatedById = actorUserId;
                        entity.CreatedOn = DateTime.Now;

                        await repository.AddAsync(entity, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New record tracked.", operationName);
                    }
                    else
                    {
                        entity = await repository.GetTrackedByIdAsync(request.Id, activeOnly: true, ct);

                        if (entity is null)
                        {
                            return new ClientProcessManagerSaveResponseDto { Id = 0 };
                        }

                        mapper.Map(request, entity);
                        entity.ModifiedById = actorUserId;
                        entity.ModifiedOn = DateTime.Now;

                        logger.LogInformation("STEP:[2] | {Operation} | Existing record updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. Id: {Id}, AffectedRows: {AffectedRows}",
                        operationName, entity.Id, affectedRows);

                    return new ClientProcessManagerSaveResponseDto { Id = entity.Id, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.IsDuplicate)
                    {
                        return ServiceResultInfo<ClientProcessManagerSaveResponseDto>
                            .ErrorResult("This mapping already exists.", HttpStatusCode.Conflict);
                    }

                    if (data.Id <= 0)
                    {
                        return ServiceResultInfo<ClientProcessManagerSaveResponseDto>
                            .ErrorResult("Record not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientProcessManagerSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Record created successfully." : "Record updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { request.Id, IsCreated = isCreated },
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
    }
}
