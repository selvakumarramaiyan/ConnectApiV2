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
    [Route("api/clients/{clientId:int}/activities")]
    [ApiController]
    public class ClientActivityController(IClientActivityService clientService, ILogger<ClientActivityController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

        // ---------- Client Activities Assign ----------
        [HttpPost]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientActivityUpsertAsync([FromBody] ClientActivityRequestDto request, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientActivityUpsertAsync | Request received. Aid: {Aid}, ClientId: {ClientId}", request.Aid, clientId);

            var result = await clientService.ClientActivityUpsertAsync(request, clientId, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("{aid:int}")]
        public async Task<IActionResult> GetClientActivityByIdAsync([FromRoute, Range(1, int.MaxValue)] int aid, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientActivityByIdAsync | Request received. Aid: {Aid}", aid);

            var result = await clientService.GetClientActivityByIdAsync(aid, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet]
        public async Task<IActionResult> GetClientActivityByClientIdAsync([FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery, Range(1, int.MaxValue)] int? processId = null, [FromQuery, Range(1, int.MaxValue)] int? subProcessId = null, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientActivityByClientIdAsync | Request received. ClientId: {ClientId}, ProcessId: {ProcessId}, SubProcessId: {SubProcessId}, IncludeInactive: {IncludeInactive}",
                clientId, processId, subProcessId, includeInactive);

            var result = await clientService.GetClientActivityByClientIdAsync(clientId, processId, subProcessId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }
        [HttpDelete("{aid:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientActivityDeleteAsync([FromRoute, Range(1, int.MaxValue)] int aid, [FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery, Range(1, int.MaxValue)] int userId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientActivityDeleteAsync | Request received. Aid: {Aid}, ClientId: {ClientId}", aid, clientId);

            var result = await clientService.ClientActivityDeleteAsync(aid, clientId, userId, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("grid")]
        public async Task<IActionResult> GetActivityGridAsync( [FromRoute, Range(1, int.MaxValue)] int clientId,[FromQuery, Range(1, int.MaxValue)] int? processId = null,[FromQuery, Range(1, int.MaxValue)] int? subProcessId = null,[FromQuery] int page = 1,[FromQuery] int pageSize = 10,[FromQuery] string? search = null,[FromQuery] string? sortBy = "ActivityName",[FromQuery] string? sortDirection = "asc",[FromQuery] bool? active = null,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetActivityGridAsync | ClientId: {ClientId}, ProcessId: {ProcessId}, SubProcessId: {SubProcessId}, Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}, Active: {Active}",
                clientId, processId, subProcessId, page, pageSize, search, sortBy, sortDirection, active);

            var result = await clientService.GetActivityGridAsync(clientId, processId, subProcessId, page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }
    }
}
