using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [Route("api/clients/{clientId:int}")]
    [ApiController]
    public class ClientCompiledController(IClientCompiledService compiledService, ILogger<ClientCompiledController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
        // ---------- Client Process Assign ----------
        [HttpPost("processes")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientCompiledUpsertAsync([FromBody] ClientProcessRequestDto request, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientCompiledUpsertAsync | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}", request.CompiledId, clientId);

            var result = await compiledService.ClientCompiledUpsertAsync(request, clientId, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("processes/{compiledId:int}")]
        public async Task<IActionResult> GetClientCompiledByIdAsync([FromRoute, Range(1, int.MaxValue)] int compiledId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledByIdAsync | Request received. CompiledId: {CompiledId}", compiledId);

            var result = await compiledService.GetClientCompiledByIdAsync(compiledId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("processes")]
        [Authorize(Roles = "500 , 504 , 505")]
        public async Task<IActionResult> GetClientCompiledByClientIdAsync([FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledByClientIdAsync | Request received. ClientId: {ClientId}, IncludeInactive: {IncludeInactive}", clientId, includeInactive);

            var result = await compiledService.GetClientCompiledByClientIdAsync(clientId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("processes/{compiledId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientCompiledDeleteAsync([FromRoute, Range(1, int.MaxValue)] int compiledId, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientCompiledDeleteAsync | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}", compiledId, clientId);

            var result = await compiledService.ClientCompiledDeleteAsync(compiledId, clientId, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("user-assigned-processes")]
        public async Task<IActionResult> GetUserAssignedProcessesAsync([FromRoute] int clientId, CancellationToken cancellationToken)
        {
            const string operation = nameof(GetUserAssignedProcessesAsync);

            if (ActorUserId <= 0)
            {
                logger.LogWarning(
                    "STEP:[1] | {Operation} | Invalid authenticated UserId.",
                    operation);

                return Unauthorized();
            }

            logger.LogInformation(
                "STEP:[1] | {Operation} | ClientId: {ClientId}, UserId: {UserId}",
                operation, clientId, ActorUserId);

            var result = await compiledService.GetUserAssignedProcessesAsync(
                clientId,
                ActorUserId,
                cancellationToken);

            logger.LogInformation(
                "STEP:[2] | {Operation} | Success: {Success}",
                operation, result.Success);

            return result.ToActionResult();
        }

        [HttpGet("processes/grid")]
        [Authorize(Roles = "500,504,505")]
        public async Task<IActionResult> GetProcessGridAsync([FromRoute, Range(1, int.MaxValue)] int clientId,[FromQuery] int page = 1,[FromQuery] int pageSize = 10,[FromQuery] string? search = null,[FromQuery] string? sortBy = "Process",[FromQuery] string? sortDirection = "asc",[FromQuery] bool? active = null,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetProcessGridAsync | ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}, Active: {Active}",
                clientId, page, pageSize, search, sortBy, sortDirection, active);

            var result = await compiledService.GetProcessGridAsync(
                clientId, page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }
        // ---------- Client SubProcess Assign ----------

        [HttpGet("subprocesses/grid")]
        public async Task<IActionResult> GetSubProcessGridAsync([FromRoute, Range(1, int.MaxValue)] int clientId,[FromQuery, Range(1, int.MaxValue)] int? parentId = null,[FromQuery] int page = 1,[FromQuery] int pageSize = 10,[FromQuery] string? search = null,[FromQuery] string? sortBy = "SubProcess",[FromQuery] string? sortDirection = "asc",[FromQuery] bool? active = null,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetSubProcessGridAsync | ClientId: {ClientId}, ParentId: {ParentId}, Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}, Active: {Active}",
                clientId, parentId, page, pageSize, search, sortBy, sortDirection, active);

            var result = await compiledService.GetSubProcessGridAsync(
                clientId, parentId, page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }
        [HttpPost("subprocesses")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientCompiledSubProcessUpsertAsync([FromBody] ClientSubProcessRequestDto request, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientCompiledSubProcessUpsertAsync | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}, ParentId: {ParentId}", request.CompiledId, clientId, request.ParentId);

            var result = await compiledService.ClientCompiledSubProcessUpsertAsync(request, clientId, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("subprocesses/{compiledId:int}")]
        public async Task<IActionResult> GetClientCompiledSubProcessByIdAsync([FromRoute, Range(1, int.MaxValue)] int compiledId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledSubProcessByIdAsync | Request received. CompiledId: {CompiledId}", compiledId);

            var result = await compiledService.GetClientCompiledSubProcessByIdAsync(compiledId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("subprocesses")]
        public async Task<IActionResult> GetClientCompiledSubProcessByClientIdAsync([FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery, Range(1, int.MaxValue)] int? parentId = null, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledSubProcessByClientIdAsync | Request received. ClientId: {ClientId}, ParentId: {ParentId}, IncludeInactive: {IncludeInactive}", clientId, parentId, includeInactive);

            var result = await compiledService.GetClientCompiledSubProcessByClientIdAsync(clientId, parentId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("subprocesses/{compiledId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientCompiledSubProcessDeleteAsync([FromRoute, Range(1, int.MaxValue)] int compiledId, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientCompiledSubProcessDeleteAsync | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}", compiledId, clientId);

            var result = await compiledService.ClientSubProcessDeleteAsync(compiledId, clientId, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }
    }
}
