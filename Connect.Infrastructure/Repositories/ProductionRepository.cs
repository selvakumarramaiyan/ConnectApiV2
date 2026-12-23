using Connect.Application.Common.Models;
using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Net;

namespace Connect.Infrastructure.Repositories
{
    public sealed class ProductionRepository(
        DapperContext dapperContext, ConnectDBContext context,
        ILogger<ProductionRepository> logger, ICAPALogRepository capaRepository) : IProductionRepository
    {
        public async Task<PagedResponseDto<ProductionListResponseDto>> GetGridAsync(
            ProductionListRequestDto request,
            int actorUserId,
            string roleId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            logger.LogInformation(
                "STEP:[3] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | RoleId: {RoleId} | Page: {Page} | PageSize: {PageSize} | Database operation started",
                operationName, actorUserId, request.ClientId, roleId, page, pageSize);

            try
            {
                var parameters = new DynamicParameters();

                // Production Grid parameters
                parameters.Add("@ClientId", request.ClientId, DbType.Int32);
                parameters.Add("@ActorUserId", actorUserId, DbType.Int32);
                parameters.Add("@RoleId", roleId, DbType.String, size: 20);
                parameters.Add("@FromDate", request.FromDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
                parameters.Add("@ToDate", request.ToDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
                parameters.Add("@Process", request.Process?.Trim(), DbType.String, size: 250);
                parameters.Add("@SubProcess", request.SubProcess?.Trim(), DbType.String, size: 250);
                parameters.Add("@Status", request.Status?.Trim(), DbType.String, size: 100);
                parameters.Add("@Search", request.Search?.Trim(), DbType.String, size: 300);
                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);

                // Additional legacy search filters
                parameters.Add("@ReferenceId", request.ReferenceId, DbType.Int32);
                parameters.Add("@ProcessedBy", request.ProcessedBy?.Trim(), DbType.String, size: 50);
                parameters.Add("@QcDate", request.QcDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
                parameters.Add("@QcProcessedBy", request.QcProcessedBy?.Trim(), DbType.String, size: 50);
                parameters.Add("@Bdm", request.Bdm?.Trim(), DbType.String, size: 300);
                parameters.Add("@AgencyId", request.AgencyId, DbType.Int32);

                var storedProcedure =
                    StoredProcedureNames.Production.sp_Get_Production_Grid_Dig;

                logger.LogInformation(
                    "Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | StoredProcedure: {StoredProcedure} | ParameterCount: {ParameterCount}",
                    operationName,
                    actorUserId,
                    request.ClientId,
                    storedProcedure,
                    parameters.ParameterNames.Count());

                // Execute stored procedure through the shared DapperContext
                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                    storedProcedure,
                    parameters,
                    cancellationToken);

                // Result 1: Production records
                var items = (await result.ReadAsync<ProductionListResponseDto>()).ToList();

                // Result 2: Total record count
                var totalCount = await result.ReadFirstAsync<int>();

                // Result 3: Dynamic grid columns
                var columns = (await result.ReadAsync<GridColumnDto>()).ToList();

                // Result 4: Dynamic grid actions
                var actionRows = (await result.ReadAsync<GridActionRow>()).ToList();

                var actions = actionRows.Select(x => new GridActionDto
                {
                    FieldName = x.FieldName,

                    Label = x.Label,

                    Type = x.Type,

                    Method = x.Method,

                    Variant = x.Variant ?? string.Empty,

                    Icon = x.Icon ?? string.Empty,

                    CssClass = x.CssClass,

                    Width = x.Width,

                    DateFormat = x.DateFormat,
                    HideWhen = string.IsNullOrWhiteSpace(x.HideWhenField)
                        ? null
                        : new ActionHideWhenDto
                        {
                            Field = x.HideWhenField,
                            Value = x.HideWhenEquals switch
                            {
                                bool boolValue => boolValue,
                                byte byteValue => byteValue != 0,
                                short shortValue => shortValue != 0,
                                int intValue => intValue != 0,
                                _ => x.HideWhenEquals
                            }
                        }
                }).ToList();

                // Result 5: Dynamic grid filters
                var filterRows = (await result.ReadAsync<GridFilterRow>()).ToList();

                var filters = filterRows.Select(filter => new GridFilterDto
                {
                    Field = filter.Field,
                    Label = filter.Label,
                    InputType = filter.InputType,
                    Format = filter.Format,
                    DropdownFunction = filter.DropdownFunction,
                    IsRequired = filter.IsRequired,
                    DefaultValue = filter.DefaultValue
                }).ToList();

                logger.LogInformation(
                    "STEP:[4] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | Items: {ItemCount} | TotalCount: {TotalCount} | Columns: {ColumnCount} | Actions: {ActionCount} | Filters: {FilterCount} | Database operation completed",
                    operationName,
                    actorUserId,
                    request.ClientId,
                    items.Count,
                    totalCount,
                    columns.Count,
                    actions.Count,
                    filters.Count);

                return new PagedResponseDto<ProductionListResponseDto>
                {
                    Items = items,
                    Columns = columns,
                    Actions = actions,
                    Filters = filters,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(
                    "Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | Database operation cancelled",
                    operationName, actorUserId, request.ClientId);

                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | RoleId: {RoleId} | Failed to retrieve Production grid",
                    operationName, actorUserId, request.ClientId, roleId);

                throw;
            }
        }

        public async Task<ProductionDetailsResponseDto?> GetByIdAsync(
            int productionId,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetByIdAsync);

            logger.LogInformation(
                "STEP:[3] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | RoleId: {RoleId} | Database operation started",
                operationName, actorUserId, productionId, roleId);

            try
            {
                var production = await context.Productions
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.ProductionId == productionId && x.Active == true,
                        cancellationToken);

                if (production is null)
                {
                    logger.LogWarning(
                        "STEP:[4] | Method: {Method} | ProductionId: {ProductionId} | Record not found",
                        operationName, productionId);

                    return null;
                }

                // Apply the existing Production Grid record-visibility rules.
                var hasAccess = await CanViewProductionAsync(
                    production.ClientId,
                    production.Process,
                    production.ProcessedBy,
                    production.QcCreatedBy,
                    production.Status,
                    actorUserId,
                    roleId,
                    cancellationToken);

                if (!hasAccess)
                {
                    logger.LogWarning(
                        "STEP:[4] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | Access denied",
                        operationName, actorUserId, productionId);

                    // Do not reveal whether an inaccessible record exists.
                    return null;
                }

                var today = DateTime.Today;
                var isCurrentMonth =
                    production.ProcessedDate.HasValue &&
                    production.ProcessedDate.Value.Year == today.Year &&
                    production.ProcessedDate.Value.Month == today.Month;

                var canEdit =
                    roleId == "500" ||
                    (roleId is "504" or "505" && isCurrentMonth);

                var canDelete =
                    roleId == "500" ||
                    (roleId == "505" && isCurrentMonth);

                var auditDate = production.QcCreatedDate?.Date;
                var hasAuditPause = !string.IsNullOrWhiteSpace(
                    production.AuditPauseComments);

                var canAudit =
                    roleId is "500" or "501" &&
                    production.AuditStatus != "Superseded" &&
                    (production.Status is "Completed" or "Pending for QC" ||
                     production.AuditStatus == "Rework") &&
                    (!hasAuditPause ||
                     auditDate is null ||
                     auditDate == today);

                var canAssign =
                    roleId is "500" or "501" or "502" or "504" or "505" &&
                    production.AuditStatus != "Superseded" &&
                    !(auditDate == today && hasAuditPause) &&
                    (
                        (auditDate < today && hasAuditPause) ||
                        roleId is "500" or "504" or "505" ||
                        (roleId is "501" or "502" &&
                         production.Status == "Awaiting Client Response")
                    );

                var canResume =
                    production.Status is not ("Completed" or "Pending for QC" or "Superseded") &&
                    !string.IsNullOrWhiteSpace(production.Comments);

                var response = new ProductionDetailsResponseDto
                {
                    ProductionId = production.ProductionId,
                    ClientId = production.ClientId,
                    UserId = production.UserId,

                    // Production
                    ReceivedDate = production.ReceivedDate,
                    ProcessedDate = production.ProcessedDate,
                    Process = production.Process,
                    SubProcess = production.SubProcess,
                    ActivityId = production.ActivityId,
                    ClientName = production.EeName,
                    Reference = production.ClientNameEmailSubject,
                    Count = production.Count,
                    ProcessTime = production.ProcessTime,
                    ProcessedBy = production.ProcessedBy,
                    Status = production.Status,
                    PauseComments = production.Comments,
                    PrevProdId = production.PrevProdId,

                    // Additional Production Details
                    StartTime = production.StartTime,
                    EndTime = production.EndTime,
                    ProcessComments = production.ProcessComments,

                    // SPLI
                    Bdm = production.Bdm,
                    EstimatedPayroll = production.EstimatedPayroll,
                    AgencyId = production.Agency,

                    // Audit
                    AuditDate = production.QcCreatedDate,
                    AuditTime = production.QcTime,
                    AuditBy = production.QcCreatedBy,
                    AuditStatus = production.AuditStatus,
                    AuditPauseComments = production.AuditPauseComments,
                    AuditPrevProdId = production.AuditPrevProdId,

                    // Additional Audit Details
                    QcStart = production.QcStart,
                    QcEnd = production.QcEnd,
                    IssueDescription = production.IssueDescription,
                    AuditError = production.AuditError,
                    AuditErrorCount = production.AuditErrorCount,

                    // Action permissions
                    CanEdit = canEdit,
                    CanDelete = canDelete,
                    CanAudit = canAudit,
                    CanAssign = canAssign,
                    CanResume = canResume
                };

                logger.LogInformation(
                    "STEP:[4] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | ClientId: {ClientId} | Database operation completed",
                    operationName, actorUserId, productionId, response.ClientId);

                return response;
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(
                    "Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | Database operation cancelled",
                    operationName, actorUserId, productionId);

                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | Failed to retrieve Production details",
                    operationName, actorUserId, productionId);

                throw;
            }
        }

        private async Task<bool> CanViewProductionAsync(
            int? clientId,
            string? process,
            string? processedBy,
            string? qcCreatedBy,
            string? status,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken)
        {
            var currentUser = actorUserId.ToString(
                System.Globalization.CultureInfo.InvariantCulture);

            // Admin: all active production records
            if (roleId == "500")
                return true;

            // Own production records
            if (processedBy == currentUser)
                return true;

            // Auditor: records where the current user performed QC
            if (roleId == "501" && qcCreatedBy == currentUser)
                return true;

            // Only these roles have assigned-process visibility
            if (roleId is not ("501" or "504" or "505"))
                return false;

            // Auditor: assigned-process records only for qualifying statuses
            if (roleId == "501" &&
                status is not ("Pending for QC" or "Rework"))
                return false;

            if (!clientId.HasValue ||
                !int.TryParse(process, out var processId))
                return false;

            // Verify that this is an eligible compiled parent process.
            var compiledProcess = await context.ClientCompiledRecords
                .AsNoTracking()
                .AnyAsync(
                    x => x.ClientId == clientId.Value &&
                         x.CompiledId == processId &&
                         x.ParentId == null &&
                         x.Psid != null,
                    cancellationToken);

            if (!compiledProcess)
                return false;

            // Reuse the existing UserProcessAssignment entity.
            int userId = Convert.ToInt32(currentUser);

            return await context.ClientProcessManagers
                .AsNoTracking()
                .AnyAsync(x =>
                    x.ClientId == clientId.Value &&
                    x.UserId == userId &&
                    x.ProcessId == processId &&
                    x.Active == 1,
                    cancellationToken);
        }

        public async Task<ProductionWriteResult> SaveAsync(
            int? productionId,
            ProductionSaveRequestDto request,
            ProductionPatchOperation? patchOperation,
            int actorUserId,
            string roleId, bool createCapa,
            CancellationToken cancellationToken = default)
        {
            const string method = nameof(SaveAsync);
            var currentUser = actorUserId.ToString(
                System.Globalization.CultureInfo.InvariantCulture);

            logger.LogInformation(
                "STEP:[3] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | RoleId: {RoleId} | PatchOperation: {PatchOperation} | Database operation started",
                method, actorUserId, productionId, roleId, patchOperation);

            try
            {
                // Production Create: INSERT
                if (!productionId.HasValue)
                {
                    if (request.Production is null || request.Audit is not null)
                    {
                        return ProductionWriteResult.Failure(
                            HttpStatusCode.BadRequest,
                            "Production details are required and Audit details must not be supplied during creation.");
                    }

                    if (roleId is not ("500" or "502" or "504" or "505"))
                    {
                        return ProductionWriteResult.Failure(
                            HttpStatusCode.Forbidden,
                            "You are not authorized to create Production records.");
                    }

                    var production = new Production
                    {
                        Active = true,
                        ProcessedBy = currentUser
                    };

                    ApplyProductionFields(production, request.Production);

                    // The authenticated user is authoritative.
                    production.ProcessedBy = currentUser;

                    await context.Productions.AddAsync(
                        production,
                        cancellationToken);

                    await context.SaveChangesAsync(cancellationToken);

                    logger.LogInformation(
                        "STEP:[4] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | Insert completed",
                        method, actorUserId, production.ProductionId);

                    return ProductionWriteResult.Success(
                        production.ProductionId,
                        true,
                        "ProductionCreate");
                }

                // All other workflows: UPDATE existing Production row
                var existing = await context.Productions
                    .FirstOrDefaultAsync(
                        x => x.ProductionId == productionId.Value &&
                             x.Active == true,
                        cancellationToken);

                if (existing is null)
                {
                    return ProductionWriteResult.Failure(
                        HttpStatusCode.NotFound,
                        "Production record not found.");
                }

                var hasAccess = await CanViewProductionAsync(
                    existing.ClientId,
                    existing.Process,
                    existing.ProcessedBy,
                    existing.QcCreatedBy,
                    existing.Status,
                    actorUserId,
                    roleId,
                    cancellationToken);

                if (!hasAccess)
                {
                    // Match the Get By ID API: do not reveal inaccessible IDs.
                    return ProductionWriteResult.Failure(
                        HttpStatusCode.NotFound,
                        "Production record not found.");
                }

                var canEdit = CanEditProduction(existing, roleId);
                var canAudit = CanAuditProduction(existing, roleId);
                string operation;

                if (!patchOperation.HasValue)
                {
                    // PUT: Production Edit or Audit Edit
                    operation = "ProductionEdit";

                    if (request.Production is null && request.Audit is null)
                    {
                        return ProductionWriteResult.Failure(
                            HttpStatusCode.BadRequest,
                            "Production or Audit details are required.");
                    }

                    // Shared Grid Edit authorization for both Update buttons.
                    if (!canEdit)
                    {
                        return ProductionWriteResult.Failure(
                            HttpStatusCode.Forbidden,
                            "You are not authorized to edit this Production record.");
                    }

                    if (request.Production is not null && request.Audit is not null)
                    {
                        return ProductionWriteResult.Failure(
                            HttpStatusCode.BadRequest,
                            "Update Production and Update Audit must be submitted separately.");
                    }


                    if (request.Production is not null)
                    {
                        // Production Edit updates only permitted fields.
                        ApplyProductionEditFields(existing, request.Production);

                        operation = "ProductionEdit";
                    }


                    if (request.Audit is not null)
                    {
                        if (string.IsNullOrWhiteSpace(existing.QcCreatedBy))
                        {
                            return ProductionWriteResult.Failure(
                                HttpStatusCode.Conflict,
                                "Audit does not exist. Use Audit Create first.");
                        }

                        ApplyAuditEditFields(existing, request.Audit);

                        // Sync Production status when Audit is not paused.
                        if (string.IsNullOrWhiteSpace(existing.AuditPauseComments))
                        {
                            SyncProductionStatusFromAudit(existing);
                        }

                        // Preserve the original audit creator and creation date.
                        operation = "AuditEdit";
                    }
                }
                else
                {
                    switch (patchOperation.Value)
                    {
                        case ProductionPatchOperation.ProductionPause:
                            {
                                operation = "ProductionPause";

                                var hasResumePermission =
                                    roleId is "500" or "504" or "505" ||
                                    existing.ProcessedBy == currentUser;

                                var canResume =
                                    existing.Status is not
                                        ("Completed" or "Pending for QC" or "Superseded") &&
                                    !string.IsNullOrWhiteSpace(existing.Comments);

                                if (!hasResumePermission)
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.Forbidden,
                                        "You are not authorized to resume this Production record.");
                                }
                                
                                if (!canResume)
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.Conflict,
                                        "Production cannot be resumed because it is not in a resumable state.");
                                }

                                if (request.Production is null)
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.BadRequest,
                                        "Production Resume details are required.");
                                }

                                // Only resume-specific fields are updated.
                                // Preserve the original Production StartTime.
                                existing.EndTime = request.Production!.EndTime;
                                existing.ProcessTime = request.Production.ProcessTime;
                                existing.ProcessComments = request.Production.ProcessComments;
                                existing.Status = request.Production.Status;
                                existing.Comments = request.Production.PauseComments;
                                existing.ProcessedBy = currentUser;

                                // Preserve the original StartTime.
                                existing.EndTime = request.Production!.EndTime;
                                existing.ProcessTime = request.Production.ProcessTime;
                                existing.ProcessComments = request.Production.ProcessComments;
                                existing.Status = request.Production.Status;
                                existing.Comments = request.Production.PauseComments;

                                if (request.Production.ProcessedDate.HasValue)
                                {
                                    existing.ProcessedDate = request.Production.ProcessedDate.Value;
                                }
                                break;
                            }

                        case ProductionPatchOperation.AuditCreate:
                            {
                                operation = "AuditCreate";

                                if (!canAudit)
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.Forbidden,
                                        "Audit Create is not permitted.");
                                }

                                if (request.Audit is null)
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.BadRequest,
                                        "Audit details are required.");
                                }

                                ApplyAuditFields(existing, request.Audit);

                                existing.QcCreatedBy = currentUser;
                                existing.QcCreatedDate = DateTime.Now;

                                // Sync Production status only for a final Audit Save.
                                if (string.IsNullOrWhiteSpace(existing.AuditPauseComments))
                                {
                                    SyncProductionStatusFromAudit(existing);
                                }

                                break;
                            }

                        case ProductionPatchOperation.AuditEdit:
                            {
                                operation = "AuditEdit";

                                if (!canAudit ||
                                    string.IsNullOrWhiteSpace(existing.QcCreatedBy) ||
                                    (roleId != "500" &&
                                     existing.QcCreatedBy != currentUser))
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.Forbidden,
                                        "Audit Edit is not permitted.");
                                }

                                if (request.Audit is null)
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.BadRequest,
                                        "Audit details are required.");
                                }

                                ApplyAuditFields(existing, request.Audit);
                                break;
                            }

                        case ProductionPatchOperation.AuditPause:
                            {
                                operation = "AuditPause";

                                var isAuditOwner =
                                    existing.QcCreatedBy == currentUser;

                                if (roleId != "500" &&
                                    !(roleId == "501" && isAuditOwner))
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.Forbidden,
                                        "Audit Resume is not permitted.");
                                }

                                if (string.IsNullOrWhiteSpace(
                                    existing.AuditPauseComments))
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.Conflict,
                                        "The audit is not paused.");
                                }

                                if (request.Audit is null)
                                {
                                    return ProductionWriteResult.Failure(
                                        HttpStatusCode.BadRequest,
                                        "Audit Resume details are required.");
                                }

                                // Preserve the original Audit QcStart.
                                existing.QcEnd = request.Audit!.QcEnd;
                                existing.QcTime = request.Audit.QcTime;
                                existing.AuditError = request.Audit.AuditError;
                                existing.AuditErrorCount = request.Audit.AuditErrorCount;
                                existing.IssueDescription = request.Audit.IssueDescription;
                                existing.AuditStatus = request.Audit.AuditStatus;
                                existing.AuditPauseComments = request.Audit.AuditPauseComments;
                                existing.QcCreatedBy = currentUser;

                                if (request.Audit.QC_Createddate.HasValue)
                                {
                                    existing.QcCreatedDate = request.Audit.QC_Createddate.Value;
                                }

                                // Only update Production status when resumed Audit is saved,
                                // not when Audit is paused again.
                                if (string.IsNullOrWhiteSpace(existing.AuditPauseComments))
                                {
                                    SyncProductionStatusFromAudit(existing);
                                }

                                break;
                            }

                        default:
                            return ProductionWriteResult.Failure(
                                HttpStatusCode.BadRequest,
                                "Invalid Production operation.");
                    }
                }


                if (createCapa)
                {
                    // Check for an existing active CAPA of the same issue type.
                    bool capaExists = await context.CAPALogs
                        .AnyAsync(x =>
                            x.ReferenceID == existing.ProductionId &&
                            x.IssueType == existing.AuditError &&
                            x.Active == true,
                            cancellationToken);

                    if (!capaExists)
                    {
                        if (!existing.ClientId.HasValue ||
                            existing.ClientId.Value <= 0)
                        {
                            return ProductionWriteResult.Failure(
                                HttpStatusCode.BadRequest,
                                "A valid Production Client ID is required for CAPA.");
                        }

                        if (!int.TryParse(existing.ProcessedBy, out int processorId) ||
                            processorId <= 0)
                        {
                            return ProductionWriteResult.Failure(
                                HttpStatusCode.BadRequest,
                                "A valid Production Processor is required for CAPA.");
                        }

                        if (!existing.AuditErrorCount.HasValue ||
                            existing.AuditErrorCount.Value <= 0)
                        {
                            return ProductionWriteResult.Failure(
                                HttpStatusCode.BadRequest,
                                "Audit Error Count must be greater than zero for CAPA.");
                        }

                        bool isSpli = existing.ClientId.Value == 6;

                        int? processId = int.TryParse(
                            existing.Process, out int parsedProcess)
                            ? parsedProcess : null;

                        int? subProcessId = int.TryParse(
                            existing.SubProcess, out int parsedSubProcess)
                            ? parsedSubProcess : null;

                        int? activityId = int.TryParse(
                            existing.ActivityId, out int parsedActivity)
                            ? parsedActivity : null;

                        if (!isSpli &&
                            (!processId.HasValue ||
                             !subProcessId.HasValue ||
                             !activityId.HasValue))
                        {
                            return ProductionWriteResult.Failure(
                                HttpStatusCode.BadRequest,
                                "Valid Process, Subprocess and Activity IDs are required for CAPA.");
                        }

                        var capa = new CAPALog
                        {
                            ReferenceID = existing.ProductionId,
                            ClientId = existing.ClientId.Value,

                            ProcessId = processId,
                            SubProcessId = subProcessId,
                            ActivityId = activityId,

                            TaskType = isSpli
                                ? existing.SubProcess
                                : null,

                            IssueType = existing.AuditError!,
                            NoOfErrors = existing.AuditErrorCount.Value,
                            IssueDate = existing.QcCreatedDate ?? DateTime.Now,
                            IssueDescription = existing.IssueDescription,

                            ReportedBy = currentUser,
                            ProcessorId = processorId,

                            ErrorCategory = null,
                            ErrorSubCategory = null,
                            RootCause = null,
                            CorrectiveAction = null,
                            PreventiveAction = null,

                            Status = "Open",

                            Active = true,
                            CreatedBy = actorUserId,
                            CreatedDate = DateTime.Now
                        };

                        await capaRepository.AddAsync(
                            capa,
                            cancellationToken);
                    }
                }

                // Save Audit, Production status and CAPA together.
                await context.SaveChangesAsync(cancellationToken);

                logger.LogInformation(
                    "STEP:[4] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | Operation: {Operation} | Update completed",
                    method, actorUserId, existing.ProductionId, operation);

                return ProductionWriteResult.Success(
                    existing.ProductionId,
                    false,
                    operation);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(
                    "Method: {Method} | ProductionId: {ProductionId} | Cancelled",
                    method, productionId);

                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Method: {Method} | ProductionId: {ProductionId} | Database operation failed",
                    method, productionId);

                throw;
            }
        }

        private static void ApplyProductionFields(
            Production entity,
            ProductionFieldsRequestDto request)
        {
            entity.ClientId = request.ClientId ?? entity.ClientId;
            entity.ReceivedDate = request.ReceivedDate;
            entity.ProcessedDate = request.ProcessedDate;
            entity.Process = request.Process?.Trim();
            entity.SubProcess = request.SubProcess?.Trim();
            entity.ActivityId = request.ActivityId?.Trim();

            entity.EeName = request.ClientName?.Trim();
            entity.ClientNameEmailSubject = request.Reference?.Trim();
            entity.Count = request.Count;

            entity.StartTime = request.StartTime;
            entity.EndTime = request.EndTime;
            entity.ProcessTime = request.ProcessTime;
            entity.Status = request.Status?.Trim();
            entity.ProcessComments = request.ProcessComments;
            entity.Comments = request.PauseComments;

            // SPLI-specific values
            entity.Bdm = request.Bdm?.Trim();
            entity.EstimatedPayroll = request.EstimatedPayroll;
            entity.Agency = request.AgencyId;
        }

        private static void ApplyAuditFields(
            Production entity,
            ProductionAuditRequestDto request)
        {
            entity.QcStart = request.QcStart;
            entity.QcEnd = request.QcEnd;
            entity.QcTime = request.QcTime;
            entity.IssueDescription = request.IssueDescription;
            entity.AuditError = request.AuditError;
            entity.AuditErrorCount = request.AuditErrorCount;
            entity.AuditStatus = request.AuditStatus;
            entity.AuditPauseComments = request.AuditPauseComments;
        }

        private static bool CanEditProduction(
            Production production,
            string roleId)
        {
            if (roleId == "500")
                return true;

            if (roleId is not ("504" or "505"))
                return false;

            if (!production.ProcessedDate.HasValue)
                return false;

            var today = DateTime.Today;
            var processedDate = production.ProcessedDate.Value;

            return processedDate.Year == today.Year &&
                   processedDate.Month == today.Month;
        }

        private static bool CanAuditProduction(
            Production production,
            string roleId)
        {
            if (roleId is not ("500" or "501"))
                return false;

            if (production.AuditStatus == "Superseded")
                return false;

            var validStatus =
                production.Status is "Completed" or "Pending for QC" ||
                production.AuditStatus == "Rework";

            if (!validStatus)
                return false;

            return string.IsNullOrWhiteSpace(production.AuditPauseComments) ||
                   !production.QcCreatedDate.HasValue ||
                   production.QcCreatedDate.Value.Date == DateTime.Today;
        }


        private static void ApplyProductionEditFields(
            Production entity,
            ProductionFieldsRequestDto request)
        {
            // Production dates
            entity.ReceivedDate = request.ReceivedDate;
            entity.ProcessedDate = request.ProcessedDate;

            // Process information
            entity.Process = request.Process?.Trim();
            entity.SubProcess = request.SubProcess?.Trim();
            entity.ActivityId = request.ActivityId?.Trim();

            // Production details
            entity.EeName = request.ClientName?.Trim();
            entity.ClientNameEmailSubject = request.Reference?.Trim();
            entity.Count = request.Count;

            // Production time
            entity.StartTime = request.StartTime;
            entity.EndTime = request.EndTime;
            entity.ProcessTime = request.ProcessTime;

            // Status and comments
            entity.Status = request.Status?.Trim();
            entity.ProcessComments = request.ProcessComments;

            // Update Processed By when a valid User ID is provided.
            if (request.ProcessedById.HasValue && request.ProcessedById.Value > 0)
            {
                entity.ProcessedBy = request.ProcessedById.Value.ToString();
            }

            // SPLI fields
            entity.Agency = request.AgencyId;
            entity.Bdm = request.Bdm?.Trim();
            entity.EstimatedPayroll = request.EstimatedPayroll;
        }


        private static void ApplyAuditEditFields(
            Production entity,
            ProductionAuditRequestDto request)
        {
            entity.AuditError = request.AuditError;
            entity.AuditErrorCount = request.AuditErrorCount;
            entity.IssueDescription = request.IssueDescription;
            entity.AuditStatus = request.AuditStatus;

            entity.QcStart = request.QcStart;
            entity.QcEnd = request.QcEnd;
            entity.QcTime = request.QcTime;

            // Update Audited By when supplied.
            if (request.AuditedById.HasValue &&
                request.AuditedById.Value > 0)
            {
                entity.QcCreatedBy = request.AuditedById.Value.ToString();
            }

            // Update Audit Created Date when supplied.
            if (request.QC_Createddate.HasValue)
            {
                entity.QcCreatedDate = request.QC_Createddate.Value;
            }
        }

        private static void SyncProductionStatusFromAudit(Production entity)
        {
            entity.Status = entity.AuditStatus?.Trim() switch
            {
                "Completed" => "Completed",
                "Rework" => "Rework",
                "Continue Processing" => "In Progress",
                _ => entity.Status
            };
        }

        public async Task<List<DropdownItemDto>> GetProductionUsersAsync(
            int clientId,
            int actorUserId,
            string roleId,
            string dropdownType,
            CancellationToken cancellationToken)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@ClientId", clientId);
            parameters.Add("@ActorUserId", actorUserId);
            parameters.Add("@RoleId", roleId);
            parameters.Add("@DropdownType", dropdownType);

            var result = await dapperContext
                .ExecuteStoredProcedureAsync<DropdownItemDto>(
                    StoredProcedureNames.Production.sp_Get_Production_Users_Dig,
                    parameters,
                    cancellationToken);

            return result.ToList();
        }

        public async Task<List<DropdownItemDto>> GetAssignableUsersAsync(
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@ActorUserId", actorUserId);
            parameters.Add("@RoleId", roleId);

            var result = await dapperContext
                .ExecuteStoredProcedureAsync<DropdownItemDto>(
                    StoredProcedureNames.Production
                        .sp_Get_Production_Assignable_Users_Dig,
                    parameters,
                    cancellationToken);

            return result.ToList();
        }

        public async Task<AssignProductionResponseDto> AssignProductionAsync(
            int productionId,
            int clientId,
            int assignedToUserId,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@OriginalProductionId", productionId);
            parameters.Add("@ClientId", clientId);
            parameters.Add("@AssignedToUserId", assignedToUserId);
            parameters.Add("@ActorUserId", actorUserId);
            parameters.Add("@RoleId", roleId);

            var result = await dapperContext
                .ExecuteStoredProcedureAsync<AssignProductionResponseDto>(
                    StoredProcedureNames.Production.sp_Assign_Production_Dig,
                    parameters,
                    cancellationToken);

            return result.FirstOrDefault()
                ?? throw new InvalidOperationException(
                    "Assignment procedure returned no result.");
        }

    }
}
