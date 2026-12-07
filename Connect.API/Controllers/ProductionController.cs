using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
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
        public async Task<IActionResult> GetGridAsync([FromQuery] ProductionListRequestDto request, [FromQuery, Range(1, int.MaxValue)] int page = 1, [FromQuery, Range(1, 100)] int pageSize = 25, CancellationToken cancellationToken = default)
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
    }
}
