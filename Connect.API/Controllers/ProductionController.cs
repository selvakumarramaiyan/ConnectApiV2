using Connect.API.Extensions;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Connect.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionController(IProductionService productionService, ILogger<ProductionController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : 0;

        private string RoleId => User.FindFirst("role")?.Value ?? string.Empty;

        [HttpGet("grid")]
        public async Task<IActionResult> GetGridAsync([FromQuery] ProductionListRequestDto request, [FromQuery, Range(1, int.MaxValue)] int page = 1, [FromQuery, Range(1, 200)] int pageSize = 50, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            var actorUserId = ActorUserId;
            var roleId = RoleId;
            var traceId = HttpContext.TraceIdentifier;

            using var logScope = logger.BeginScope(
                new Dictionary<string, object>
                {
                    ["TraceId"] = traceId,
                    ["UserId"] = actorUserId,
                    ["ClientId"] = request.ClientId ?? 0
                });

            logger.LogInformation(
                "STEP:[1] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | RoleId: {RoleId} | Page: {Page} | PageSize: {PageSize} | TraceId: {TraceId}",
                operationName,
                actorUserId,
                request.ClientId,
                roleId,
                page,
                pageSize,
                traceId);

            if (actorUserId <= 0 || string.IsNullOrWhiteSpace(roleId))
            {
                logger.LogWarning(
                    "STEP:[6] | Method: {Method} | StatusCode: 401 | Invalid user claims | TraceId: {TraceId}",
                    operationName,
                    traceId);

                return Unauthorized();
            }

            var result = await productionService.GetGridAsync(
                request,
                actorUserId,
                roleId,
                page,
                pageSize,
                cancellationToken);

            var response = result.ToActionResult();

            var statusCode = response switch
            {
                ObjectResult objectResult => objectResult.StatusCode ?? 200,
                StatusCodeResult statusResult => statusResult.StatusCode,
                _ => 200
            };

            logger.LogInformation(
                "STEP:[6] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | StatusCode: {StatusCode} | TraceId: {TraceId}",
                operationName,
                actorUserId,
                request.ClientId,
                statusCode,
                traceId);

            return response;
        }

        [HttpGet("{productionId:int}")]
        [Authorize]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute] int productionId,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetByIdAsync);

            var actorUserId = ActorUserId;
            var roleId = RoleId;
            var traceId = HttpContext.TraceIdentifier;

            using var logScope = logger.BeginScope(
                new Dictionary<string, object>
                {
                    ["TraceId"] = traceId,
                    ["UserId"] = actorUserId,
                    ["ProductionId"] = productionId
                });

            logger.LogInformation(
                "STEP:[1] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | RoleId: {RoleId} | TraceId: {TraceId}",
                operationName,
                actorUserId,
                productionId,
                roleId,
                traceId);

            if (actorUserId <= 0 || string.IsNullOrWhiteSpace(roleId))
            {
                logger.LogWarning(
                    "STEP:[6] | Method: {Method} | StatusCode: 401 | Invalid user claims | TraceId: {TraceId}",
                    operationName,
                    traceId);

                return Unauthorized();
            }

            var result = await productionService.GetByIdAsync(
                productionId,
                actorUserId,
                roleId,
                cancellationToken);

            var response = result.ToActionResult();

            var statusCode = response switch
            {
                ObjectResult objectResult => objectResult.StatusCode ?? 200,
                StatusCodeResult statusResult => statusResult.StatusCode,
                _ => 200
            };

            logger.LogInformation(
                "STEP:[6] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | StatusCode: {StatusCode} | TraceId: {TraceId}",
                operationName,
                actorUserId,
                productionId,
                statusCode,
                traceId);

            return response;
        }


        #region Production & Audit Write APIs

        // 1. Production Create - INSERT
        [HttpPost]
        [Authorize]
        public Task<IActionResult> CreateAsync(
            [FromBody] ProductionFieldsRequestDto request,
            CancellationToken cancellationToken)
        {
            var saveRequest = new ProductionSaveRequestDto
            {
                Production = request
            };

            return ExecuteWriteAsync(
                nameof(CreateAsync),
                null,
                () => productionService.CreateAsync(
                    saveRequest,
                    ActorUserId,
                    RoleId,
                    cancellationToken));
        }

        // 2. Production Pause - UPDATE
        [HttpPatch("{productionId:int}/pause")]
        [Authorize]
        public Task<IActionResult> PauseProductionAsync(
            [FromRoute] int productionId,
            [FromBody] ProductionPauseRequestDto request,
            CancellationToken cancellationToken)
        {
            var patchRequest = new ProductionPatchRequestDto
            {
                Operation = ProductionPatchOperation.ProductionPause,
                Production = new ProductionFieldsRequestDto
                {
                    EndTime = request.EndTime,
                    ProcessTime = request.ProcessTime,
                    Status = request.Status,
                    ProcessComments = request.ProcessComments,
                    PauseComments = request.PauseComments,
                    ProcessedById = request.ProcessedById,
                    ProcessedDate = request.ProcessedDate
                }
            };

            return ExecuteWriteAsync(
                nameof(PauseProductionAsync),
                productionId,
                () => productionService.PatchAsync(
                    productionId,
                    patchRequest,
                    ActorUserId,
                    RoleId,
                    cancellationToken));
        }

        // 3. Production Edit - UPDATE
        [HttpPut("{productionId:int}")]
        [Authorize]
        public Task<IActionResult> UpdateProductionAsync(
            [FromRoute] int productionId,
            [FromBody] ProductionEditRequestDto request,
            CancellationToken cancellationToken)
        {
            return ExecuteWriteAsync(
                nameof(UpdateProductionAsync),
                productionId,
                () => productionService.UpdateAsync(
                    productionId,
                    request,
                    ActorUserId,
                    RoleId,
                    cancellationToken));
        }

        // 4. Audit Create - UPDATE existing Production record
        [HttpPost("{productionId:int}/audit")]
        [Authorize]
        public Task<IActionResult> CreateAuditAsync(
            [FromRoute] int productionId,
            [FromBody] ProductionAuditRequestDto request,
            CancellationToken cancellationToken)
        {
            var patchRequest = new ProductionPatchRequestDto
            {
                Operation = ProductionPatchOperation.AuditCreate,
                Audit = request
            };

            return ExecuteWriteAsync(
                nameof(CreateAuditAsync),
                productionId,
                () => productionService.PatchAsync(
                    productionId,
                    patchRequest,
                    ActorUserId,
                    RoleId,
                    cancellationToken));
        }

        // 5. Audit Pause - UPDATE
        [HttpPatch("{productionId:int}/audit/pause")]
        [Authorize]
        public Task<IActionResult> PauseAuditAsync(
            [FromRoute] int productionId,
            [FromBody] AuditPauseRequestDto request,
            CancellationToken cancellationToken)
        {
            var patchRequest = new ProductionPatchRequestDto
            {
                Operation = ProductionPatchOperation.AuditPause,
                Audit = new ProductionAuditRequestDto
                {
                    QcEnd = request.QcEnd,
                    QcTime = request.QcTime,
                    AuditError = request.AuditError,
                    AuditErrorCount = request.AuditErrorCount,
                    IssueDescription = request.IssueDescription,
                    AuditStatus = request.AuditStatus,
                    AuditPauseComments = request.AuditPauseComments,
                    AuditedById = request.AuditedById,
                    QC_Createddate = request.QC_Createddate
                }
            };

            return ExecuteWriteAsync(
                nameof(PauseAuditAsync),
                productionId,
                () => productionService.PatchAsync(
                    productionId,
                    patchRequest,
                    ActorUserId,
                    RoleId,
                    cancellationToken));
        }

        // 6. Audit Edit - UPDATE
        [HttpPut("{productionId:int}/audit")]
        [Authorize]
        public Task<IActionResult> UpdateAuditAsync(
            [FromRoute] int productionId,
            [FromBody] ProductionAuditEditRequestDto request,
            CancellationToken cancellationToken)
        {
            return ExecuteWriteAsync(
                nameof(UpdateAuditAsync),
                productionId,
                () => productionService.UpdateAuditAsync(
                    productionId,
                    request,
                    ActorUserId,
                    RoleId,
                    cancellationToken));
        }

        #endregion

        private async Task<IActionResult> ExecuteWriteAsync(
            string operationName,
            int? productionId,
            Func<Task<ServiceResultInfo<ProductionUpsertResponseDto>>> action)
        {
            var actorUserId = ActorUserId;
            var roleId = RoleId;
            var traceId = HttpContext.TraceIdentifier;

            using var logScope = logger.BeginScope(
                new Dictionary<string, object>
                {
                    ["TraceId"] = traceId,
                    ["UserId"] = actorUserId,
                    ["ProductionId"] = productionId ?? 0
                });

            logger.LogInformation(
                "STEP:[1] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | RoleId: {RoleId} | TraceId: {TraceId}",
                operationName,
                actorUserId,
                productionId,
                roleId,
                traceId);

            if (actorUserId <= 0 || string.IsNullOrWhiteSpace(roleId))
            {
                logger.LogWarning(
                    "STEP:[6] | Method: {Method} | StatusCode: 401 | Invalid authenticated claims | TraceId: {TraceId}",
                    operationName,
                    traceId);

                return Unauthorized();
            }

            if (productionId.HasValue && productionId <= 0)
            {
                return BadRequest("Invalid Production ID.");
            }

            var result = await action();
            var response = result.ToActionResult();

            var statusCode = response switch
            {
                ObjectResult objectResult => objectResult.StatusCode ?? 200,
                StatusCodeResult statusResult => statusResult.StatusCode,
                _ => 200
            };

            logger.LogInformation(
                "STEP:[6] | Method: {Method} | UserId: {UserId} | ProductionId: {ProductionId} | StatusCode: {StatusCode} | TraceId: {TraceId}",
                operationName,
                actorUserId,
                productionId,
                statusCode,
                traceId);

            return response;
        }

        [HttpGet("processed-by-users")]
        public async Task<IActionResult> GetProcessedByUsers(
            [FromQuery] string? clientId,
            CancellationToken cancellationToken)
        {
            int.TryParse(clientId, out var parsedClientId);

            var result = await productionService.GetProductionUsersAsync(
                parsedClientId,
                ActorUserId,
                RoleId,
                "ProcessedBy",
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("qc-processed-by-users")]
        public async Task<IActionResult> GetQcProcessedByUsers(
            [FromQuery] string? clientId,
            CancellationToken cancellationToken)
        {
            int.TryParse(clientId, out var parsedClientId);

            var result = await productionService.GetProductionUsersAsync(
                parsedClientId,
                ActorUserId,
                RoleId,
                "QCProcessedBy",
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("assignable-users")]
        public async Task<IActionResult> GetAssignableUsers(
            CancellationToken cancellationToken)
        {
            var result = await productionService.GetAssignableUsersAsync(
                ActorUserId,
                RoleId,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost("{productionId:int}/assign")]
        public async Task<IActionResult> AssignProduction(
            [FromRoute] int productionId,
            [FromBody] AssignProductionRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await productionService.AssignProductionAsync(
                productionId,
                request,
                ActorUserId,
                RoleId,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("{productionId:int:min(1)}")]
        public async Task<IActionResult> DeleteProduction(
            [FromRoute] int productionId,
            [FromQuery] DeleteProductionRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await productionService.DeleteProductionAsync(
                productionId,
                request,
                ActorUserId,
                RoleId,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("process-hierarchy/download")]
        public async Task<IActionResult> DownloadProcessHierarchy(
           [FromQuery] ProcessHierarchyRequestDto request,
           CancellationToken cancellationToken)
        {
            var result = await productionService.DownloadProcessHierarchyAsync(
                request.ClientId!.Value,
                ActorUserId,
                cancellationToken);

            if (result is null)
                return NotFound("No Process Hierarchy records found.");

            return File(result.Content, result.ContentType, result.FileName);
        }

        [HttpGet("missing-production-template/download")]
        public async Task<IActionResult> DownloadMissingProductionTemplate(
            CancellationToken cancellationToken)
        {
            var result = await productionService.DownloadMissingProductionTemplateAsync(
                ActorUserId,
                cancellationToken);

            if (result is null)
                return NotFound("Missing Production template file not found.");

            return File(result.Content, result.ContentType, result.FileName);
        }

    }
}
