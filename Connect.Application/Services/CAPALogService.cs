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
    public class CAPALogService(ICAPALogRepository repository, IUnitOfWork unitOfWork, ILogger<CAPALogService> logger, IMapper mapper) : ICAPALogService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<CAPALogResponseDto>>> GetGridAsync(int loggedInUserId, string roleId, int month, int year, int page, int pageSize, string? search, string? sortBy, string? sortDirection, long? capaId, long? referenceId, string? status, CancellationToken cancellationToken = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            sortDirection = string.Equals(
                sortDirection, "DESC",
                StringComparison.OrdinalIgnoreCase)
                    ? "DESC"
                    : "ASC";

            if (month < 1 || month > 12)
                throw new ArgumentException("Invalid month.");

            if (year < 1)
                throw new ArgumentException("Invalid year.");

            try
            {
                return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                    dbCall: async ct =>
                    {
                        return await repository.GetGridAsync(
                            loggedInUserId,
                            roleId,
                            month,
                            year,
                            page,
                            pageSize,
                            search,
                            sortBy,
                            sortDirection,
                            capaId,
                            referenceId,
                            status,
                            ct);
                    },
                    resultHandler: data =>
                        ServiceResultInfo<PagedResponseDto<CAPALogResponseDto>>
                            .SuccessResult(
                                "CAPA records retrieved successfully.",
                                data,
                                HttpStatusCode.OK),
                    logger: logger,
                    operationName: "GetCAPAGridAsync",
                    logContext: new
                    {
                        loggedInUserId,
                        roleId,
                        month,
                        year,
                        page,
                        pageSize,
                        search,
                        sortBy,
                        sortDirection,
                        capaId,
                        referenceId,
                        status
                    },
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "CAPA grid service failed.");
                throw;
            }
        }
        public async Task<ServiceResultInfo<CAPASaveResponseDto>> UpsertAsync(CAPALogRequestDto request, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

            if (request is null)
            {
                return ServiceResultInfo<CAPASaveResponseDto>.ErrorResult(
                    "CAPA details are required.",
                    HttpStatusCode.BadRequest);
            }
            // Business Validation
            var validationErrors = ValidateBusinessRules(request);

            if (validationErrors.Count > 0)
            {
                logger.LogWarning(
                    "STEP:[1] | {Operation} | CAPA business validation failed. Errors: {Errors}",
                    operationName,
                    string.Join(" | ", validationErrors));

                return ServiceResultInfo<CAPASaveResponseDto>.ErrorResult(
                    string.Join(" ", validationErrors),
                    HttpStatusCode.BadRequest);
            }

            bool isCreated = request.CAPAID == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | CAPA validation completed. CAPAID: {CAPAID}, IsCreated: {IsCreated}",
                operationName, request.CAPAID, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    CAPALog capa;

                    if (isCreated)
                    {
                        logger.LogInformation(
                            "STEP:[2] | {Operation} | Creating new CAPA.",
                            operationName);

                        capa = new CAPALog
                        {
                            Active = true,
                            CreatedBy = userId,
                            CreatedDate = DateTime.Now
                        };

                        mapper.Map(request, capa);

                        // Protect system-managed fields
                        capa.CAPAID = 0;
                        capa.Active = true;
                        capa.CreatedBy = userId;
                        capa.CreatedDate = DateTime.Now;

                        await repository.AddAsync(capa, ct);
                    }
                    else
                    {
                        logger.LogInformation(
                            "STEP:[2] | {Operation} | Updating CAPA. CAPAID: {CAPAID}",
                            operationName, request.CAPAID);

                        capa = await repository.GetTrackedByIdAsync(
                            request.CAPAID, ct);

                        if (capa is null || !capa.Active)
                        {
                            return new CAPASaveResponseDto
                            {
                                CAPAID = 0,
                                IsCreated = false
                            };
                        }

                        mapper.Map(request, capa);

                        // Protect system-managed fields
                        capa.CAPAID = request.CAPAID;
                        capa.ModifiedBy = userId;
                        capa.ModifiedDate = DateTime.Now;
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. CAPAID: {CAPAID}, AffectedRows: {AffectedRows}",
                        operationName, capa.CAPAID, affectedRows);

                    return new CAPASaveResponseDto
                    {
                        CAPAID = capa.CAPAID,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    if (data.CAPAID <= 0)
                    {
                        return ServiceResultInfo<CAPASaveResponseDto>.ErrorResult(
                            "CAPA record not found.",
                            HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<CAPASaveResponseDto>.SuccessResult(
                        data.IsCreated
                            ? "CAPA record created successfully."
                            : "CAPA record updated successfully.",
                        data,
                        data.IsCreated
                            ? HttpStatusCode.Created
                            : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { request.CAPAID, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<CAPALogResponseDto>> GetByIdAsync(long capaId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetByIdAsync);

            if (capaId <= 0)
            {
                return ServiceResultInfo<CAPALogResponseDto>.ErrorResult(
                    "Invalid CAPA ID.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<CAPALogResponseDto>(
                dbCall: ct => repository.GetByIdAsync(capaId, ct)!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<CAPALogResponseDto>.ErrorResult(
                            "CAPA record not found.",
                            HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<CAPALogResponseDto>.SuccessResult(
                        "CAPA details retrieved successfully.",
                        data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { CAPAID = capaId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<bool>> DeleteAsync(long capaId, int userId, string Username, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteAsync);

            if (capaId <= 0)
            {
                return ServiceResultInfo<bool>.ErrorResult(
                    "Invalid CAPA ID.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    bool deleted = await repository.DeleteAsync(
                        capaId, userId, Username, ct);

                    if (deleted)
                        await unitOfWork.SaveChangesAsync(ct);

                    return deleted;
                },
                resultHandler: deleted =>
                {
                    if (!deleted)
                    {
                        return ServiceResultInfo<bool>.ErrorResult(
                            "CAPA record not found.",
                            HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<bool>.SuccessResult(
                        "CAPA record deleted successfully.",
                        true);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { CAPAID = capaId, UserId = userId },
                cancellationToken: cancellationToken);
        }

        //Capa Error master 
        public async Task<ServiceResultInfo<List<CAPAErrorMasterResponseDto>>> GetCapaErrorAllAsync(CancellationToken ct = default)
        {
            const string operation = nameof(GetCapaErrorAllAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async token =>
                {
                    var entities = await repository.GetCapaErrorAllAsync(token);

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
        public async Task<ServiceResultInfo<CAPAErrorMasterResponseDto>> GetCapaErrorByIdAsync( int id,CancellationToken ct = default)
        {
            const string operation = nameof(GetCapaErrorByIdAsync);

            if (id <= 0)
            {
                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Valid Error ID is required.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async token =>
                {
                    var entity = await repository.GetCapaErrorByIdAsync(id, token);

                    return entity == null
                        ? null
                        : mapper.Map<CAPAErrorMasterResponseDto>(entity);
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
        public async Task<ServiceResultInfo<CAPAErrorMasterResponseDto>> CapaErrorUpsertAsync(CAPAErrorMasterRequestDto request,int userId,CancellationToken ct = default)
        {
            const string operation = nameof(CapaErrorUpsertAsync);

            if (request == null)
            {
                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "CAPA error details are required.",
                    HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.ErrorName))
            {
                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Error Name is required.",
                    HttpStatusCode.BadRequest);
            }

            if (request.ErrorName.Trim().Length > 200)
            {
                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Error Name cannot exceed 200 characters.",
                    HttpStatusCode.BadRequest);
            }

            if (request.SortOrder < 0)
            {
                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Sort Order cannot be negative.",
                    HttpStatusCode.BadRequest);
            }

            bool isCreated = request.ErrorId == 0;

            if (request.ErrorId < 0)
            {
                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Invalid Error ID.",
                    HttpStatusCode.BadRequest);
            }

            if (request.ParentErrorId.HasValue)
            {
                if (request.ParentErrorId.Value <= 0 ||
                    request.ParentErrorId.Value == request.ErrorId)
                {
                    return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                        "Invalid Parent Error ID.",
                        HttpStatusCode.BadRequest);
                }

                bool parentExists = await repository.ParentExistsAsync(
                    request.ParentErrorId.Value, ct);

                if (!parentExists)
                {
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
                return ServiceResultInfo<CAPAErrorMasterResponseDto>.ErrorResult(
                    "Error Name already exists under the selected parent.",
                    HttpStatusCode.Conflict);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async token =>
                {
                    CAPAErrorMaster? entity;

                    if (isCreated)
                    {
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
                        entity = await repository.GetCapaErrorTrackedByIdAsync(
                            request.ErrorId, token);

                        if (entity == null)
                            return null;

                        if (!entity.Active)
                            return null;

                        mapper.Map(request, entity);

                        entity.ErrorId = request.ErrorId;
                    }

                    await unitOfWork.SaveChangesAsync(token);

                    var response = mapper.Map<CAPAErrorMasterResponseDto>(entity);

                    if (entity.ParentErrorId.HasValue)
                    {
                        var parent = await repository.GetCapaErrorByIdAsync(
                            entity.ParentErrorId.Value, token);

                        response.ParentErrorName = parent?.ErrorName;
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

            if (id <= 0)
            {
                return ServiceResultInfo<bool>.ErrorResult(
                    "Valid Error ID is required.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async token =>
                {
                    var entity = await repository.GetCapaErrorTrackedByIdAsync(id, token);

                    if (entity == null || !entity.Active)
                        return false;

                    bool hasChildren = await repository.HasChildrenAsync(id, token);

                    if (hasChildren)
                        return false;

                    entity.Active = false;

                    await unitOfWork.SaveChangesAsync(token);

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

        //helpers method 
        private List<string> ValidateBusinessRules(CAPALogRequestDto request)
        {
            var errors = new List<string>();

            // Issue Date
            if (request.IssueDate == DateTime.MinValue)
            {
                errors.Add("Enter a valid Issue Date.");
            }

            // SPLI Client Validation
            if (request.ClientId == 6)
            {
                if (string.IsNullOrWhiteSpace(request.TaskType) ||
                    request.TaskType == "0")
                {
                    errors.Add("Task Type is required for SPLI client.");
                }
            }
            else
            {
                if (!request.ProcessId.HasValue || request.ProcessId == 0)
                {
                    errors.Add("Process is required.");
                }

                if (!request.SubProcessId.HasValue || request.SubProcessId == 0)
                {
                    errors.Add("Subprocess is required.");
                }

                if (!request.ActivityId.HasValue || request.ActivityId == 0)
                {
                    errors.Add("Activity is required.");
                }
            }

            // Closed Status = 3
            if (request.Status == "3")
            {
                if (string.IsNullOrWhiteSpace(request.IssueDescription))
                    errors.Add("Issue Description is required when closing the CAPA.");

                if (string.IsNullOrWhiteSpace(request.RootCause))
                    errors.Add("Root Cause is required when closing the CAPA.");

                if (string.IsNullOrWhiteSpace(request.CorrectiveAction))
                    errors.Add("Corrective Action is required when closing the CAPA.");

                if (string.IsNullOrWhiteSpace(request.PreventiveAction))
                    errors.Add("Preventive Action is required when closing the CAPA.");

                if (string.IsNullOrWhiteSpace(request.FrequencyOfIssue) ||
                    request.FrequencyOfIssue == "0")
                {
                    errors.Add("Frequency of Issue is required when closing the CAPA.");
                }

                // Issue Corrected Date
                if (!request.IssueCorrectedDate.HasValue)
                {
                    errors.Add("Issue Corrected Date is required when closing the CAPA.");
                }
                else if (request.IssueDate != DateTime.MinValue &&
                         request.IssueCorrectedDate.Value.Date < request.IssueDate.Date)
                {
                    errors.Add("Issue Corrected Date cannot be earlier than the Issue Date.");
                }

                // Employees Affected
                if (!request.EmployeesAffected.HasValue)
                {
                    errors.Add("Number of Employees Affected is required when closing the CAPA.");
                }
                else if (request.EmployeesAffected.Value < 0)
                {
                    errors.Add("Number of Employees Affected cannot be negative.");
                }
            }

            return errors;
        }

    }
}
