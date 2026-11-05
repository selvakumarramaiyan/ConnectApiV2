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
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Connect.Application.Services
{

    public class ProcessService(IProcessRepository repository,
        IUnitOfWork unitOfWork, IMapper mapper, ILogger<ProcessService> logger) : IProcessService
    {
        public async Task<ServiceResultInfo<ProcessSaveResponseDto>> UpsertAsync(ProcessRequestDto request, int UserID, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

            bool isCreated = request.Id == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. Id: {Id}, IsCreated: {IsCreated}",
                operationName, request.Id, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var name = request.ProcessName.Trim();

                    if (await repository.ExistsByNameAsync(name, isCreated ? null : request.Id, ct))
                    {
                        return new ProcessSaveResponseDto { IsDuplicate = true };
                    }

                    ProcessMaster process;

                    if (isCreated)
                    {
                        process = mapper.Map<ProcessMaster>(request);

                        process.Active = 1;
                        process.CreatedBy = UserID;
                        process.CreatedOn = DateTime.Now;

                        await repository.AddAsync(process, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New process tracked.", operationName);
                    }
                    else
                    {
                        process = await repository.GetTrackedByIdAsync(request.Id, activeOnly: false, ct);

                        if (process is null)
                        {
                            return new ProcessSaveResponseDto { Id = 0 };
                        }

                        mapper.Map(request, process);

                        process.ModifiedBy = UserID;
                        process.ModifiedOn = DateTime.Now;

                        logger.LogInformation("STEP:[2] | {Operation} | Existing process updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. Id: {Id}, AffectedRows: {AffectedRows}",
                        operationName, process.Id, affectedRows);

                    return new ProcessSaveResponseDto { Id = process.Id, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.IsDuplicate)
                    {
                        return ServiceResultInfo<ProcessSaveResponseDto>
                            .ErrorResult("Process already exists.", HttpStatusCode.Conflict);
                    }

                    if (data.Id <= 0)
                    {
                        return ServiceResultInfo<ProcessSaveResponseDto>
                            .ErrorResult("Process not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ProcessSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Process created successfully." : "Process updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { request.Id, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<ProcessResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetByIdAsync(id, ct),
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ProcessResponseDto>
                            .ErrorResult("Process not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ProcessResponseDto>
                        .SuccessResult("Process retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetByIdAsync),
                logContext: new { Id = id },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<List<ProcessResponseDto>>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetAllAsync(includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ProcessResponseDto>>
                    .SuccessResult("Processes retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetAllAsync),
                logContext: new { IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<ProcessDeleteResponseDto>> DeleteAsync(int id, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var process = await repository.GetTrackedByIdAsync(id, activeOnly: true, ct);

                    if (process is null)
                    {
                        return new ProcessDeleteResponseDto { Id = 0 };
                    }

                    // Soft delete
                    process.Active = 0;
                    process.ModifiedBy = userId;
                    process.ModifiedOn = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | Process deactivated. Id: {Id}, AffectedRows: {AffectedRows}",
                        operationName, process.Id, affectedRows);

                    return new ProcessDeleteResponseDto { Id = process.Id };
                },
                resultHandler: data =>
                {
                    if (data.Id <= 0)
                    {
                        return ServiceResultInfo<ProcessDeleteResponseDto>
                            .ErrorResult("Process not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ProcessDeleteResponseDto>
                        .SuccessResult("Process deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { Id = id },
                cancellationToken: cancellationToken);
        }
    }
}
