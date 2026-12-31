using Connect.API.Extensions;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Services;
using Connect.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [Route("api/clients/{clientId:int}/contacts")]
    [ApiController]
    public class ClientContactController(IClientContactService clientContactService, ILogger<ClientContact> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
        private string ActorUsername => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;
        [HttpPost]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientContactUpsertAsync([FromBody] ClientContactRequestDto request, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientContactUpsertAsync | Request received. Ccid: {Ccid}, ClientId: {ClientId}", request.Ccid, clientId);

            var result = await clientContactService.ClientContactUpsertAsync(request,clientId ,ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("{ccid:int}")]
        public async Task<IActionResult> GetClientContactByIdAsync([FromRoute] int ccid, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientContactByIdAsync | Request received. Ccid: {Ccid}", ccid);

            var result = await clientContactService.GetClientContactByIdAsync(ccid, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet]
        public async Task<IActionResult> GetClientContactByClientIdAsync([FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientContactByClientIdAsync | Request received. ClientId: {ClientId}", clientId);

            var result = await clientContactService.GetClientContactByClientIdAsync(clientId, cancellationToken);

            return result.ToActionResult();
        }
        [HttpDelete("{ccid:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientContactDeleteAsync([FromRoute] int ccid, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientContactDeleteAsync | Request received. Ccid: {Ccid}, ClientId: {ClientId}", ccid, clientId);

            var result = await clientContactService.ClientContactDeleteAsync(ccid, clientId, ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("grid")]
        public async Task<IActionResult> GetGridAsync( [FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortBy = "ContactName", [FromQuery] string? sortDirection = "asc", [FromQuery] bool? active = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetGridAsync | Request received. ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                clientId, page, pageSize, search, sortBy, sortDirection);

            var result = await clientContactService.GetGridAsync(clientId, page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("dropdown")]
        public async Task<IActionResult> GetClientContactDropdownAsync([FromRoute] int clientId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientContactDropdownAsync | ClientId: {ClientId}",
                clientId);

            var result = await clientContactService.GetClientContactDropdownAsync(clientId, cancellationToken);

            return result.ToActionResult();
        }
    }
}
