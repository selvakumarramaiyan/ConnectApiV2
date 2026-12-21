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
    public class MiscellaneousMasterService(IMiscellaneousMasterRepository repository,IUnitOfWork unitOfWork, IMapper mapper, ILogger<MiscellaneousMasterService> logger) : IMiscellaneousMasterService
    {
        public async Task<ServiceResultInfo<MiscellaneousMasterSaveResponseDto>> UpsertAsync(MiscellaneousMasterRequestDto request, int UserId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

            bool isCreated = request.MiscellaneousId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. MiscellaneousId: {MiscellaneousId}, IsCreated: {IsCreated}",
                operationName, request.MiscellaneousId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var masterType = request.MasterType.Trim();
                    var masterCode = request.MasterCode.Trim();

                    if (await repository.ExistsByTypeAndCodeAsync(masterType, masterCode, isCreated ? null : request.MiscellaneousId, ct))
                    {
                        return new MiscellaneousMasterSaveResponseDto { IsDuplicate = true };
                    }

                    MiscellaneousMaster item;

                    if (isCreated)
                    {
                        item = mapper.Map<MiscellaneousMaster>(request);

                        item.CreatedBy = UserId;
                        item.CreatedOn = DateTime.Now;

                        await repository.AddAsync(item, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New item tracked.", operationName);
                    }
                    else
                    {
                        item = await repository.GetTrackedByIdAsync(request.MiscellaneousId, activeOnly: false, ct) ?? null!;

                        if (item is null)
                        {
                            return new MiscellaneousMasterSaveResponseDto { MiscellaneousId = 0 };
                        }

                        mapper.Map(request, item);

                        item.ModifiedBy = UserId;
                        item.ModifiedOn = DateTime.Now;

                        logger.LogInformation("STEP:[2] | {Operation} | Existing item updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. MiscellaneousId: {MiscellaneousId}, AffectedRows: {AffectedRows}",
                        operationName, item.MiscellaneousId, affectedRows);

                    return new MiscellaneousMasterSaveResponseDto { MiscellaneousId = item.MiscellaneousId, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.IsDuplicate)
                    {
                        return ServiceResultInfo<MiscellaneousMasterSaveResponseDto>
                            .ErrorResult("An item with this Master Type and Master Code already exists.", HttpStatusCode.Conflict);
                    }

                    if (data.MiscellaneousId <= 0)
                    {
                        return ServiceResultInfo<MiscellaneousMasterSaveResponseDto>
                            .ErrorResult("Item not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<MiscellaneousMasterSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Item created successfully." : "Item updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { request.MiscellaneousId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<MiscellaneousMasterResponseDto?>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetByIdAsync(id, ct),
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<MiscellaneousMasterResponseDto>
                            .ErrorResult("Item not found.", HttpStatusCode.NotFound)!;
                    }

                    return ServiceResultInfo<MiscellaneousMasterResponseDto>
                        .SuccessResult("Item retrieved successfully.", data)!;
                },
                logger: logger,
                operationName: nameof(GetByIdAsync),
                logContext: new { Id = id },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<MiscellaneousMasterResponseDto>>> GetAllAsync(string? masterType = null, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            var type = string.IsNullOrWhiteSpace(masterType) ? null : masterType.Trim();

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetAllAsync(type, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<MiscellaneousMasterResponseDto>>
                    .SuccessResult("Items retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetAllAsync),
                logContext: new { MasterType = type, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<MiscellaneousMasterDeleteResponseDto>> DeleteAsync(int id, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var item = await repository.GetTrackedByIdAsync(id, activeOnly: true, ct);

                    if (item is null)
                    {
                        return new MiscellaneousMasterDeleteResponseDto { MiscellaneousId = 0 };
                    }

                    // Soft delete
                    item.IsActive = false;
                    item.ModifiedBy = userId;
                    item.ModifiedOn = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | Item deactivated. MiscellaneousId: {MiscellaneousId}, AffectedRows: {AffectedRows}",
                        operationName, item.MiscellaneousId, affectedRows);

                    return new MiscellaneousMasterDeleteResponseDto { MiscellaneousId = item.MiscellaneousId };
                },
                resultHandler: data =>
                {
                    if (data.MiscellaneousId <= 0)
                    {
                        return ServiceResultInfo<MiscellaneousMasterDeleteResponseDto>
                            .ErrorResult("Item not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<MiscellaneousMasterDeleteResponseDto>
                        .SuccessResult("Item deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { Id = id },
                cancellationToken: cancellationToken);
        }
    }
}
