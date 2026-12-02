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
            const string operationName = "GetCAPAGridAsync";

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. UserId: {UserId}, RoleId: {RoleId}, Month: {Month}, Year: {Year}, Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}, CAPAID: {CAPAID}, ReferenceId: {ReferenceId}, Status: {Status}",
                operationName, loggedInUserId, roleId, month, year, page, pageSize, search, sortBy, sortDirection, capaId, referenceId, status);

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            sortDirection = string.Equals(
                sortDirection, "DESC",
                StringComparison.OrdinalIgnoreCase)
                    ? "DESC"
                    : "ASC";
            var currentDate = DateTime.Now;
            if (month < 1 || month > 12)
            {
                month = currentDate.Month;
                logger.LogWarning("STEP:[2] | {Operation} | Invalid month. Month: {Month}", operationName, month);
                //throw new ArgumentException("Invalid month.");
            }

            if (year < 1)
            {
                year = currentDate.Year;
                logger.LogWarning("STEP:[2] | {Operation} | Invalid year. Year: {Year}", operationName, year);
                //throw new ArgumentException("Invalid year.");
            }

            logger.LogInformation(
                "STEP:[2] | {Operation} | Validation completed. Page: {Page}, PageSize: {PageSize}, SortDirection: {SortDirection}",
                operationName, page, pageSize, sortDirection);

            try
            {
                return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                    dbCall: async ct =>
                    {
                        logger.LogInformation("STEP:[3] | {Operation} | Fetching CAPA grid from repository.", operationName);
                        var data = await repository.GetGridAsync(loggedInUserId,roleId,month,year,page,pageSize,search,sortBy,sortDirection,capaId,referenceId,status,ct);
                        logger.LogInformation(
                            "STEP:[4] | {Operation} | CAPA grid retrieved. ReturnedCount: {ReturnedCount}, TotalCount: {TotalCount}",
                            operationName, data.Items.Count(), data.TotalCount);
                        return data;
                    },
                    resultHandler: data =>
                        ServiceResultInfo<PagedResponseDto<CAPALogResponseDto>>
                            .SuccessResult(
                                "CAPA records retrieved successfully.",
                                data,
                                HttpStatusCode.OK),
                    logger: logger,
                    operationName: operationName,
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
                logger.LogError(ex, "{Operation} | CAPA grid service failed.", operationName);
                throw;
            }
        }
        public async Task<ServiceResultInfo<CAPASaveResponseDto>> UpsertAsync(CAPALogRequestDto request, int userId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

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
                "STEP:[1] | {Operation} | CAPA validation completed. CAPAID: {CAPAID}, IsCreated: {IsCreated}, UserId: {UserId}",
                operationName, request.CAPAID, isCreated, userId);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    CAPALog? capa;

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
                            logger.LogWarning(
                                "STEP:[2] | {Operation} | CAPA not found or inactive. CAPAID: {CAPAID}",
                                operationName, request.CAPAID);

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

            logger.LogInformation("STEP:[1] | {Operation} | Request received. CAPAID: {CAPAID}", operationName, capaId);

            if (capaId <= 0)
            {
                logger.LogWarning("STEP:[1] | {Operation} | Invalid CAPA ID. CAPAID: {CAPAID}", operationName, capaId);

                return ServiceResultInfo<CAPALogResponseDto>.ErrorResult(
                    "Invalid CAPA ID.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<CAPALogResponseDto>(
                dbCall: async ct =>
                {
                    logger.LogInformation("STEP:[2] | {Operation} | Fetching CAPA from repository. CAPAID: {CAPAID}", operationName, capaId);

                    var data = await repository.GetByIdAsync(capaId, ct);

                    logger.LogInformation("STEP:[3] | {Operation} | CAPA lookup completed. CAPAID: {CAPAID}, Found: {Found}", operationName, capaId, data is not null);

                    return data!;
                },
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

            logger.LogInformation("STEP:[1] | {Operation} | Request received. CAPAID: {CAPAID}, UserId: {UserId}", operationName, capaId, userId);

            if (capaId <= 0)
            {
                logger.LogWarning("STEP:[1] | {Operation} | Invalid CAPA ID. CAPAID: {CAPAID}", operationName, capaId);

                return ServiceResultInfo<bool>.ErrorResult(
                    "Invalid CAPA ID.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    logger.LogInformation("STEP:[2] | {Operation} | Deactivating CAPA. CAPAID: {CAPAID}", operationName, capaId);

                    bool deleted = await repository.DeleteAsync(
                        capaId, userId, Username, ct);

                    if (deleted)
                    {
                        int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                        logger.LogInformation(
                            "STEP:[3] | {Operation} | Delete saved. CAPAID: {CAPAID}, AffectedRows: {AffectedRows}",
                            operationName, capaId, affectedRows);
                    }
                    else
                    {
                        logger.LogWarning(
                            "STEP:[3] | {Operation} | CAPA not found or already inactive. CAPAID: {CAPAID}",
                            operationName, capaId);
                    }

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
        public async Task<ServiceResultInfo<List<CAPAErrorMasterResponseDto>>> GetCapaErrorAllAsync(string type,int? errorId, CancellationToken ct = default)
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
                    var entities = await repository.GetCapaErrorAllAsync(normalizedType,errorId,token);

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
