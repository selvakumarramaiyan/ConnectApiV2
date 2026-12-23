using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services
{
    public sealed class ProductionService(IProductionRepository repository, ILogger<ProductionService> logger) : IProductionService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<ProductionListResponseDto>>> GetGridAsync(ProductionListRequestDto request, int actorUserId, string roleId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            logger.LogInformation(
                "STEP:[2] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | RoleId: {RoleId} | Business operation started",
                operationName,
                actorUserId,
                request.ClientId,
                roleId);

            var result = await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetGridAsync(
                    request,
                    actorUserId,
                    roleId,
                    page,
                    pageSize,
                    ct),
                resultHandler: data =>
                    ServiceResultInfo<PagedResponseDto<ProductionListResponseDto>>.SuccessResult(
                        "Production records retrieved successfully.",
                        data,
                        HttpStatusCode.OK),
                logger: logger,
                operationName: operationName,
                logContext: new
                {
                    request.ClientId,
                    actorUserId,
                    roleId,
                    page,
                    pageSize
                },
                cancellationToken: cancellationToken);

            logger.LogInformation(
                "STEP:[5] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | Business operation completed",
                operationName,
                actorUserId,
                request.ClientId);

            return result;
        }

        public async Task<ServiceResultInfo<ProductionDetailsResponseDto>> GetByIdAsync(
            int productionId,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetByIdAsync);

            logger.LogInformation(
                "STEP:[2] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | RoleId: {RoleId} | Business operation started",
                operationName, actorUserId, productionId, roleId);

            if (productionId <= 0)
            {
                return ServiceResultInfo<ProductionDetailsResponseDto>.ErrorResult(
                    "Invalid Production ID.",
                    HttpStatusCode.BadRequest);
            }

            var result = await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct => (await repository.GetByIdAsync(
                    productionId,
                    actorUserId,
                    roleId,
                    ct))!,

                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ProductionDetailsResponseDto>.ErrorResult(
                            "Production record not found.",
                            HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ProductionDetailsResponseDto>.SuccessResult(
                        "Production details retrieved successfully.",
                        data,
                        HttpStatusCode.OK);
                },

                logger: logger,
                operationName: operationName,

                logContext: new
                {
                    productionId,
                    actorUserId,
                    roleId
                },

                cancellationToken: cancellationToken);

            logger.LogInformation(
                "STEP:[5] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | Business operation completed",
                operationName, actorUserId, productionId);

            return result;
        }

        public Task<ServiceResultInfo<ProductionUpsertResponseDto>> CreateAsync(
            ProductionSaveRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default)
        {
            return SaveAsync(
                null,
                request,
                null,
                actorUserId,
                roleId,
                cancellationToken);
        }

        public Task<ServiceResultInfo<ProductionUpsertResponseDto>> UpdateAsync(
            int productionId,
            ProductionEditRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default)
        {
            var saveRequest = new ProductionSaveRequestDto
            {
                Production = new ProductionFieldsRequestDto
                {
                    ReceivedDate = request.ReceivedDate,
                    ProcessedDate = request.ProcessedDate,
                    Process = request.Process,
                    SubProcess = request.SubProcess,
                    ActivityId = request.ActivityId,
                    ClientName = request.ClientName,
                    Reference = request.Reference,
                    Count = request.Count,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    ProcessTime = request.ProcessTime,
                    Status = request.Status,
                    ProcessComments = request.ProcessComments,
                    ProcessedById = request.ProcessedById,

                    // SPLI
                    AgencyId = request.AgencyId,
                    Bdm = request.Bdm,
                    EstimatedPayroll = request.EstimatedPayroll
                }
            };

            return SaveAsync(
                productionId,
                saveRequest,
                null,
                actorUserId,
                roleId,
                cancellationToken);
        }

        // Audit Edit - UPDATE
        public Task<ServiceResultInfo<ProductionUpsertResponseDto>> UpdateAuditAsync(
            int productionId,
            ProductionAuditEditRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default)
        {
            var saveRequest = new ProductionSaveRequestDto
            {
                Audit = new ProductionAuditRequestDto
                {
                    AuditError = request.AuditError,
                    AuditErrorCount = request.AuditErrorCount,
                    IssueDescription = request.IssueDescription,
                    AuditStatus = request.AuditStatus,
                    QcStart = request.QcStart,
                    QcEnd = request.QcEnd,
                    QcTime = request.QcTime,
                    AuditedById = request.AuditedById,
                    QC_Createddate = request.QC_Createddate
                }
            };

            return SaveAsync(
                productionId,
                saveRequest,
                null,
                actorUserId,
                roleId,
                cancellationToken);
        }

        public Task<ServiceResultInfo<ProductionUpsertResponseDto>> PatchAsync(
            int productionId,
            ProductionPatchRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default)
        {
            var saveRequest = new ProductionSaveRequestDto
            {
                Production = request.Production,
                Audit = request.Audit
            };

            return SaveAsync(
                productionId,
                saveRequest,
                request.Operation,
                actorUserId,
                roleId,
                cancellationToken);
        }

        private async Task<ServiceResultInfo<ProductionUpsertResponseDto>> SaveAsync(
            int? productionId,
            ProductionSaveRequestDto request,
            ProductionPatchOperation? patchOperation,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken)
        {
            const string method = nameof(SaveAsync);

            logger.LogInformation(
                "STEP:[2] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | RoleId: {RoleId} | Operation: {Operation} | Business operation started",
                method, actorUserId, productionId, roleId, patchOperation);

            if (actorUserId <= 0 || string.IsNullOrWhiteSpace(roleId))
            {
                return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                    "Invalid authenticated user.",
                    HttpStatusCode.Unauthorized);
            }

            if (productionId.HasValue && productionId.Value <= 0)
            {
                return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                    "Invalid Production ID.",
                    HttpStatusCode.BadRequest);
            }

            if (request.Production is null && request.Audit is null)
            {
                return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                    "Production or Audit details are required.",
                    HttpStatusCode.BadRequest);
            }

            // Creation requires a Production section.
            if (!productionId.HasValue && request.Production is null)
            {
                return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                    "Production details are required.",
                    HttpStatusCode.BadRequest);
            }

            if (!productionId.HasValue && request.Audit is not null)
            {
                return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                    "Audit details cannot be supplied during Production creation.",
                    HttpStatusCode.BadRequest);
            }

            // Standard Production validation.
            // Resume is a partial workflow, so do not require every field.
            var validateFullProduction =
                request.Production is not null &&
                patchOperation is null;

            if (validateFullProduction)
            {
                var production = request.Production!;

                if (!productionId.HasValue &&
                    (!production.ClientId.HasValue ||
                     production.ClientId.Value <= 0))
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "A valid Client ID is required.",
                        HttpStatusCode.BadRequest);
                }

                if (string.IsNullOrWhiteSpace(production.Process) ||
                    string.IsNullOrWhiteSpace(production.SubProcess))
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "Process and Subprocess are required.",
                        HttpStatusCode.BadRequest);
                }

                if (production.Count.HasValue && production.Count <= 0)
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "Production Count must be greater than zero.",
                        HttpStatusCode.BadRequest);
                }

                if (production.ReceivedDate.HasValue &&
                    production.ProcessedDate.HasValue &&
                    production.ReceivedDate > production.ProcessedDate)
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "Received Date cannot be greater than Processed Date.",
                        HttpStatusCode.BadRequest);
                }

                // SPLI Count rule.
                if (production.ClientId == 6)
                    production.Count = 1;
            }

            if (patchOperation.HasValue)
            {
                if (!Enum.IsDefined(patchOperation.Value))
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "Invalid Production operation.",
                        HttpStatusCode.BadRequest);
                }

                var isProductionOperation =
                    patchOperation == ProductionPatchOperation.ProductionPause;

                if (isProductionOperation &&
                    (request.Production is null || request.Audit is not null))
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "Production Resume requires only Production details.",
                        HttpStatusCode.BadRequest);
                }

                if (!isProductionOperation &&
                    (request.Audit is null || request.Production is not null))
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "The selected Audit operation requires only Audit details.",
                        HttpStatusCode.BadRequest);
                }

                if (isProductionOperation &&
                    string.IsNullOrWhiteSpace(request.Production?.Status))
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "Production Resume status is required.",
                        HttpStatusCode.BadRequest);
                }
            }

            if (patchOperation == ProductionPatchOperation.ProductionPause)
            {
                if (request.Production?.ProcessedById != actorUserId)
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "Processed By ID must match the authenticated user.",
                        HttpStatusCode.Forbidden);
                }
            }

            if (patchOperation == ProductionPatchOperation.AuditPause)
            {
                if (request.Audit?.AuditedById != actorUserId)
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        "Audited By ID must match the authenticated user.",
                        HttpStatusCode.Forbidden);
                }
            }

            #region Production & Audit Time Validation

            // 1. Production Create and Production Edit
            // Start Time must be less than End Time.
            bool validateProductionTime =
                patchOperation is null &&
                request.Production is not null;

            if (validateProductionTime)
            {
                var production = request.Production!;

                var validationError = ProductionTimeValidator.ValidateRange(
                    production.StartTime,
                    production.EndTime,
                    "Production Start Time",
                    "Production End Time");

                if (validationError is not null)
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        validationError,
                        HttpStatusCode.BadRequest);
                }
            }

            // 2. Production Pause
            // Validate only End Time. Original Start Time is preserved.
            if (patchOperation == ProductionPatchOperation.ProductionPause)
            {
                var validationError = ProductionTimeValidator.ValidateSingle(
                    request.Production?.EndTime,
                    "Production End Time");

                if (validationError is not null)
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        validationError,
                        HttpStatusCode.BadRequest);
                }
            }

            // 3. Audit Create and Audit Edit
            // QC Start Time must be less than QC End Time.
            bool validateAuditTime =
                patchOperation == ProductionPatchOperation.AuditCreate ||
                (patchOperation is null && request.Audit is not null);

            if (validateAuditTime)
            {
                var audit = request.Audit!;

                var validationError = ProductionTimeValidator.ValidateRange(
                    audit.QcStart,
                    audit.QcEnd,
                    "Audit Start Time",
                    "Audit End Time");

                if (validationError is not null)
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        validationError,
                        HttpStatusCode.BadRequest);
                }
            }

            // 4. Audit Pause
            // Validate only QC End Time. Original QC Start Time is preserved.
            if (patchOperation == ProductionPatchOperation.AuditPause)
            {
                var validationError = ProductionTimeValidator.ValidateSingle(
                    request.Audit?.QcEnd,
                    "Audit End Time");

                if (validationError is not null)
                {
                    return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                        validationError,
                        HttpStatusCode.BadRequest);
                }
            }

            #endregion

            bool createCapa = ShouldCreateCapa(request, patchOperation);

            var dbResult = await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.SaveAsync(
                    productionId, 
                    request,
                    patchOperation,
                    actorUserId,
                    roleId,
                    createCapa,
                    ct),

                resultHandler: data =>
                {
                    if (!data.IsSuccess || data.Data is null)
                    {
                        return ServiceResultInfo<ProductionWriteResult>.ErrorResult(
                            data.Message,
                            data.StatusCode);
                    }

                    return ServiceResultInfo<ProductionWriteResult>.SuccessResult(
                        data.Message,
                        data,
                        data.StatusCode);
                },

                logger: logger,
                operationName: method,
                logContext: new
                {
                    productionId,
                    actorUserId,
                    roleId,
                    patchOperation
                },
                cancellationToken: cancellationToken);

            // Convert the repository result into the API response DTO.
            if (!dbResult.Success || dbResult.Data?.Data is null)
            {
                return ServiceResultInfo<ProductionUpsertResponseDto>.ErrorResult(
                    dbResult.Message,
                    dbResult.StatusCode,
                    dbResult.Errors);
            }

            logger.LogInformation(
                "STEP:[5] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | Business operation completed",
                method, actorUserId, productionId);

            return ServiceResultInfo<ProductionUpsertResponseDto>.SuccessResult(
                dbResult.Message,
                dbResult.Data.Data,
                dbResult.StatusCode);

        }

        private static bool ShouldCreateCapa(
            ProductionSaveRequestDto request,
            ProductionPatchOperation? patchOperation)
        {
            // Only Audit Create and resumed Audit final Save.
            if (patchOperation is not (
                ProductionPatchOperation.AuditCreate or
                ProductionPatchOperation.AuditPause))
            {
                return false;
            }

            var audit = request.Audit;

            if (audit is null)
                return false;

            // A nonempty pause reason means an intermediate Pause.
            if (!string.IsNullOrWhiteSpace(audit.AuditPauseComments))
                return false;

            return string.Equals(
                       audit.AuditStatus?.Trim(),
                       "Rework",
                       StringComparison.OrdinalIgnoreCase)
            &&
            (
                string.Equals(
                    audit.AuditError?.Trim(),
                    "Internal",
                    StringComparison.OrdinalIgnoreCase)
                ||
                string.Equals(
                    audit.AuditError?.Trim(),
                    "External",
                    StringComparison.OrdinalIgnoreCase)
            );
        }

        public async Task<ServiceResultInfo<PagedResponseDto<DropdownItemDto>>> GetProductionUsersAsync(
            int clientId,
            int actorUserId,
            string roleId,
            string dropdownType,
            CancellationToken cancellationToken)
        {
            if (clientId <= 0)
                return ServiceResultInfo<PagedResponseDto<DropdownItemDto>>
                    .ErrorResult("Client ID is required.", HttpStatusCode.BadRequest);

            if (actorUserId <= 0)
                return ServiceResultInfo<PagedResponseDto<DropdownItemDto>>
                    .ErrorResult("Invalid authenticated user.", HttpStatusCode.Unauthorized);

            if (dropdownType is not ("ProcessedBy" or "QCProcessedBy"))
                return ServiceResultInfo<PagedResponseDto<DropdownItemDto>>
                    .ErrorResult("Invalid dropdown type.", HttpStatusCode.BadRequest);

            var users = await repository.GetProductionUsersAsync(
                clientId,
                actorUserId,
                roleId,
                dropdownType,
                cancellationToken);

            var response = new PagedResponseDto<DropdownItemDto>
            {
                Items = users,
                TotalCount = users.Count
            };

            return ServiceResultInfo<PagedResponseDto<DropdownItemDto>>
                .SuccessResult("Production users retrieved successfully.", response);
        }

        public async Task<ServiceResultInfo<PagedResponseDto<DropdownItemDto>>> GetAssignableUsersAsync(
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken)
        {
            if (actorUserId <= 0)
                return ServiceResultInfo<PagedResponseDto<DropdownItemDto>>
                    .ErrorResult(
                        "Invalid authenticated user.",
                        HttpStatusCode.Unauthorized);

            logger.LogInformation(
                "STEP:[1] | GetAssignableUsers | UserId:{UserId} | RoleId:{RoleId}",
                actorUserId, roleId);

            var users = await repository.GetAssignableUsersAsync(
                actorUserId,
                roleId,
                cancellationToken);

            var response = new PagedResponseDto<DropdownItemDto>
            {
                Items = users,
                TotalCount = users.Count
            };

            return ServiceResultInfo<PagedResponseDto<DropdownItemDto>>
                .SuccessResult(
                    "Assignable employees retrieved successfully.",
                    response);
        }

        public async Task<ServiceResultInfo<AssignProductionResponseDto>> AssignProductionAsync(
            int productionId,
            AssignProductionRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken)
        {
            if (actorUserId <= 0)
                return ServiceResultInfo<AssignProductionResponseDto>
                    .ErrorResult(
                        "Invalid authenticated user.",
                        HttpStatusCode.Unauthorized);

            if (productionId <= 0)
                return ServiceResultInfo<AssignProductionResponseDto>
                    .ErrorResult(
                        "Production ID is required.",
                        HttpStatusCode.BadRequest);

            if (request.ClientId is null or <= 0)
                return ServiceResultInfo<AssignProductionResponseDto>
                    .ErrorResult(
                        "Client ID is required.",
                        HttpStatusCode.BadRequest);

            if (request.AssignedToUserId is null or <= 0)
                return ServiceResultInfo<AssignProductionResponseDto>
                    .ErrorResult(
                        "Assign employee is required.",
                        HttpStatusCode.BadRequest);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                async ct => await repository.AssignProductionAsync(
                    productionId,
                    request.ClientId.Value,
                    request.AssignedToUserId.Value,
                    actorUserId,
                    roleId,
                    ct),
                result => ServiceResultInfo<AssignProductionResponseDto>
                    .SuccessResult(
                        "Production assigned successfully.",
                        result),
                logger,
                "AssignProduction",
                new
                {
                    ActorUserId = actorUserId,
                    ProductionId = productionId,
                    ClientId = request.ClientId,
                    AssignedToUserId = request.AssignedToUserId
                },
                cancellationToken);
        }

    }
}
