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
    public class CapaErrorsService(ICapaErrorsRepository repository, IUnitOfWork unitOfWork, ILogger<CapaErrorsService> logger, IMapper mapper) : ICapaErrorsService
    {
        //Capa Error master
        public async Task<ServiceResultInfo<List<CAPAErrorMasterResponseDto>>> GetCapaErrorAllAsync(string type, int? errorId, CancellationToken ct = default)
        {
            const string operation = nameof(GetCapaErrorAllAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. Type: {Type}, ErrorId: {ErrorId}",
                operation, type, errorId);

            var normalizedType = type.Trim();

            if (!new[] { "All", "Error", "SubError" }
                .Contains(normalizedType, StringComparer.OrdinalIgnoreCase))
            {
                return ServiceResultInfo<List<CAPAErrorMasterResponseDto>>.ErrorResult(
                    "Invalid type. Allowed values: All, Error, SubError.",
                    HttpStatusCode.BadRequest);
            }

            if (normalizedType.Equals("SubError", StringComparison.OrdinalIgnoreCase)
                && (!errorId.HasValue || errorId <= 0))
            {
                return ServiceResultInfo<List<CAPAErrorMasterResponseDto>>.ErrorResult(
                    "ErrorId is required for SubError type.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async token =>
                {
                    var entities = await repository.GetCapaErrorAllAsync(normalizedType, errorId, token);

                    logger.LogInformation(
                        "STEP:[2] | {Operation} | Records retrieved. Count: {Count}",
                        operation, entities.Count);

                    return mapper.Map<List<CAPAErrorMasterResponseDto>>(entities);
                },
                resultHandler: data =>
                    ServiceResultInfo<List<CAPAErrorMasterResponseDto>>.SuccessResult(
                        "CAPA error master records retrieved successfully.",
                        data,
                        HttpStatusCode.OK),
                logger: logger,
                operationName: operation,
                cancellationToken: ct);
        }
        public async Task<ServiceResultInfo<CAPAErrorMasterResponseDto>> GetCapaErrorByIdAsync(int id, CancellationToken ct = default)
        {
            const string operation = nameof(GetCapaErrorByIdAsync);

            logger.LogInformation("STEP:[1] | {Operation} | Request received. ErrorId: {ErrorId}", operation, id);

            if (id <= 0)
            {
                logger.LogWarning("STEP:[1] | {Operation} | Invalid Error ID. ErrorId: {ErrorId}", operation, id);

                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Valid Error ID is required.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async token =>
                {
                    logger.LogInformation("STEP:[2] | {Operation} | Fetching CAPA error master. ErrorId: {ErrorId}", operation, id);

                    var entity = (await repository.GetCapaErrorByIdAsync(id, token))!;

                    logger.LogInformation("STEP:[3] | {Operation} | Lookup completed. ErrorId: {ErrorId}, Found: {Found}", operation, id, entity is not null);

                    return mapper.Map<CAPAErrorMasterResponseDto>(entity);
                },
                resultHandler: data =>
                    data == null
                        ? ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                            "CAPA error master record not found.",
                            HttpStatusCode.NotFound)
                        : ServiceResultInfo<CAPAErrorMasterResponseDto>.SuccessResult(
                            "CAPA error master record retrieved successfully.",
                            data,
                            HttpStatusCode.OK),
                logger: logger,
                operationName: operation,
                logContext: new { id },
                cancellationToken: ct);
        }
        public async Task<ServiceResultInfo<CAPAErrorMasterResponseDto>> CapaErrorUpsertAsync(CAPAErrorMasterRequestDto request, int userId, CancellationToken ct = default)
        {
            const string operation = nameof(CapaErrorUpsertAsync);

            if (request == null)
            {
                logger.LogWarning("STEP:[1] | {Operation} | CAPA error details are required.", operation);

                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "CAPA error details are required.",
                    HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.ErrorName))
            {
                logger.LogWarning("STEP:[1] | {Operation} | Error Name is required.", operation);

                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Error Name is required.",
                    HttpStatusCode.BadRequest);
            }

            if (request.ErrorName.Trim().Length > 200)
            {
                logger.LogWarning("STEP:[1] | {Operation} | Error Name exceeds 200 characters. Length: {Length}", operation, request.ErrorName.Trim().Length);

                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Error Name cannot exceed 200 characters.",
                    HttpStatusCode.BadRequest);
            }

            if (request.SortOrder < 0)
            {
                logger.LogWarning("STEP:[1] | {Operation} | Sort Order cannot be negative. SortOrder: {SortOrder}", operation, request.SortOrder);

                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Sort Order cannot be negative.",
                    HttpStatusCode.BadRequest);
            }

            bool isCreated = request.ErrorId == 0;

            if (request.ErrorId < 0)
            {
                logger.LogWarning("STEP:[1] | {Operation} | Invalid Error ID. ErrorId: {ErrorId}", operation, request.ErrorId);

                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Invalid Error ID.",
                    HttpStatusCode.BadRequest);
            }

            if (request.ParentErrorId.HasValue)
            {
                if (request.ParentErrorId.Value <= 0 ||
                    request.ParentErrorId.Value == request.ErrorId)
                {
                    logger.LogWarning(
                        "STEP:[1] | {Operation} | Invalid Parent Error ID. ErrorId: {ErrorId}, ParentErrorId: {ParentErrorId}",
                        operation, request.ErrorId, request.ParentErrorId);

                    return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                        "Invalid Parent Error ID.",
                        HttpStatusCode.BadRequest);
                }

                bool parentExists = await repository.ParentExistsAsync(
                    request.ParentErrorId.Value, ct);

                if (!parentExists)
                {
                    logger.LogWarning(
                        "STEP:[1] | {Operation} | Parent error record not found or inactive. ParentErrorId: {ParentErrorId}",
                        operation, request.ParentErrorId);

                    return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                        "Parent error record not found or inactive.",
                        HttpStatusCode.BadRequest);
                }
            }

            bool duplicateExists = await repository.ExistsAsync(
                request.ErrorName.Trim(),
                request.ParentErrorId,
                request.ErrorId,
                ct);

            if (duplicateExists)
            {
                logger.LogWarning(
                    "STEP:[1] | {Operation} | Duplicate error name under the selected parent. ErrorName: {ErrorName}, ParentErrorId: {ParentErrorId}",
                    operation, request.ErrorName.Trim(), request.ParentErrorId);

                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Error Name already exists under the selected parent.",
                    HttpStatusCode.Conflict);
            }

            logger.LogInformation(
                "STEP:[1] | {Operation} | Validation completed. ErrorId: {ErrorId}, ParentErrorId: {ParentErrorId}, IsCreated: {IsCreated}, UserId: {UserId}",
                operation, request.ErrorId, request.ParentErrorId, isCreated, userId);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<CAPAErrorMasterResponseDto>(
                dbCall: async token =>
                {
                    CAPAErrorMaster? entity;

                    if (isCreated)
                    {
                        logger.LogInformation("STEP:[2] | {Operation} | Creating new CAPA error master.", operation);

                        entity = new CAPAErrorMaster
                        {
                            CreatedDate = DateTime.Now,
                            Active = request.Active
                        };

                        mapper.Map(request, entity);

                        entity.ErrorId = 0;
                        entity.CreatedDate = DateTime.Now;
                        entity.Active = request.Active;

                        await repository.AddCapaErrorAsync(entity, token);
                    }
                    else
                    {
                        logger.LogInformation("STEP:[2] | {Operation} | Updating CAPA error master. ErrorId: {ErrorId}", operation, request.ErrorId);

                        entity = await repository.GetCapaErrorTrackedByIdAsync(
                            request.ErrorId, token);

                        if (entity == null)
                        {
                            logger.LogWarning("STEP:[2] | {Operation} | CAPA error master not found. ErrorId: {ErrorId}", operation, request.ErrorId);
                            return null!;
                        }

                        if (!entity.Active)
                        {
                            logger.LogWarning("STEP:[2] | {Operation} | CAPA error master is inactive. ErrorId: {ErrorId}", operation, request.ErrorId);
                            return null!;
                        }

                        mapper.Map(request, entity);

                        entity.ErrorId = request.ErrorId;
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(token);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. ErrorId: {ErrorId}, AffectedRows: {AffectedRows}",
                        operation, entity.ErrorId, affectedRows);

                    var response = mapper.Map<CAPAErrorMasterResponseDto>(entity);

                    if (entity.ParentErrorId.HasValue)
                    {
                        var parent = await repository.GetCapaErrorByIdAsync(
                            entity.ParentErrorId.Value, token);

                        response.ParentErrorName = parent?.ErrorName;

                        logger.LogInformation(
                            "STEP:[4] | {Operation} | Parent name resolved. ParentErrorId: {ParentErrorId}, Found: {Found}",
                            operation, entity.ParentErrorId, parent is not null);
                    }

                    return response;
                },
                resultHandler: data =>
                    data == null
                        ? ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                            "CAPA error master record not found or inactive.",
                            HttpStatusCode.NotFound)
                        : ServiceResultInfo<CAPAErrorMasterResponseDto>.SuccessResult(
                            isCreated
                                ? "CAPA error master created successfully."
                                : "CAPA error master updated successfully.",
                            data,
                            isCreated
                                ? HttpStatusCode.Created
                                : HttpStatusCode.OK),
                logger: logger,
                operationName: operation,
                logContext: new
                {
                    request.ErrorId,
                    request.ParentErrorId,
                    IsCreated = isCreated
                },
                cancellationToken: ct);
        }
        public async Task<ServiceResultInfo<bool>> CapaErrorDeleteAsync(int id, CancellationToken ct = default)
        {
            const string operation = nameof(CapaErrorDeleteAsync);

            logger.LogInformation("STEP:[1] | {Operation} | Request received. ErrorId: {ErrorId}", operation, id);

            if (id <= 0)
            {
                logger.LogWarning("STEP:[1] | {Operation} | Invalid Error ID. ErrorId: {ErrorId}", operation, id);

                return ServiceResultInfo<bool>.ErrorResult(
                    "Valid Error ID is required.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async token =>
                {
                    var entity = await repository.GetCapaErrorTrackedByIdAsync(id, token);

                    if (entity == null || !entity.Active)
                    {
                        logger.LogWarning("STEP:[2] | {Operation} | Record not found or inactive. ErrorId: {ErrorId}", operation, id);
                        return false;
                    }

                    bool hasChildren = await repository.HasChildrenAsync(id, token);

                    if (hasChildren)
                    {
                        logger.LogWarning("STEP:[2] | {Operation} | Record has active child records. ErrorId: {ErrorId}", operation, id);
                        return false;
                    }

                    entity.Active = false;

                    int affectedRows = await unitOfWork.SaveChangesAsync(token);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Record deactivated. ErrorId: {ErrorId}, AffectedRows: {AffectedRows}",
                        operation, id, affectedRows);

                    return true;
                },
                resultHandler: data =>
                    !data
                        ? ServiceResultInfo<bool>.ErrorResult(
                            "Record not found, inactive, or has active child records.",
                            HttpStatusCode.Conflict)
                        : ServiceResultInfo<bool>.SuccessResult(
                            "CAPA error master deleted successfully.",
                            true,
                            HttpStatusCode.OK),
                logger: logger,
                operationName: operation,
                logContext: new { id },
                cancellationToken: ct);
        }
        //End
    }
}
