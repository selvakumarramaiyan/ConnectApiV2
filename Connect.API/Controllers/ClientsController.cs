using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController(IClientService clientService, ILogger<ClientsController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
        private string ActorUsername => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;
        [HttpPost]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> UpsertAsync([FromBody] ClientDemographicsRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | UpsertAsync | Request received. ClientId: {ClientId}", request.ClientId);

            var result = await clientService.UpsertAsync(request,ActorUserId, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("{clientId:int}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Request received. ClientId: {ClientId}", clientId);

            var result = await clientService.GetByIdAsync(clientId, cancellationToken);

            return result.ToActionResult();
        }
        [HttpDelete("{clientId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientDeleteAsync( [FromRoute] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientDeleteAsync | Request received. ClientId: {ClientId}",  clientId);

            var result = await clientService.ClientDeleteAsync(clientId, ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("grid")]       
        [Authorize(Roles = "500 , 504 , 505")]
        public async Task<IActionResult> GetGridAsync( [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null,  [FromQuery] string? sortBy = "ClientName",[FromQuery] string? sortDirection = "asc",  CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetGridAsync | Request received. Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}", page, pageSize, search, sortBy, sortDirection);

            var result = await clientService.GetGridAsync(page, pageSize, search, sortBy, sortDirection, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | Request received ");

            var result = await clientService.GetAllAsync(cancellationToken);

            return result.ToActionResult();
        }


    }
}
