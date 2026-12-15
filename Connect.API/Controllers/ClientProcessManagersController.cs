using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Connect.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{

    [ApiController]
    [Route("api/client-process-managers")]
    [Produces("application/json")]
    public class ClientProcessManagersController(IClientProcessManagerService service , ILogger<ClientProcessManagersController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
        private string Username => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;

        /// <summary>List mappings with optional filters.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] int? clientId, [FromQuery] int? processId, [FromQuery] int? managerUserId, [FromQuery] int? userId, [FromQuery] bool? active, CancellationToken ct)
           => (await service.GetAllAsync(clientId, processId, managerUserId, userId, active, ct)).ToActionResult();
        /// <summary>Get one mapping by id.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id, CancellationToken ct)
            => (await service.GetByIdAsync(id, ct)).ToActionResult();
        /// <summary>Create (Id = 0) or update (Id > 0) a mapping.</summary>
        [HttpPost]
        [Authorize(Roles = "500,505")]
        public async Task<IActionResult> UpsertAsync([FromBody] ClientProcessManagerRequestDto request, CancellationToken ct)
            => (await service.UpsertAsync(request, ActorUserId, Username, ct)).ToActionResult();
        /// <summary>Delete (deactivate) a mapping.</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken ct)
            => (await service.DeleteAsync(id, ActorUserId, ct)).ToActionResult();
        [HttpGet("grid")]
        [Authorize(Roles = "500,504,505")]
        public async Task<IActionResult> GetProcessManagerGridAsync([FromQuery, Range(1, int.MaxValue)] int? clientId,[FromQuery, Range(1, int.MaxValue)] int? processId = null,[FromQuery, Range(1, int.MaxValue)] int? managerUserId = null,[FromQuery, Range(1, int.MaxValue)] int? userId = null,[FromQuery] int page = 1,[FromQuery] int pageSize = 10,[FromQuery] string? search = null,[FromQuery] string? sortBy = "Id",[FromQuery] string? sortDirection = "desc",[FromQuery] bool? active = null,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetProcessManagerGridAsync | ClientId: {ClientId}, ProcessId: {ProcessId}, ManagerUserId: {ManagerUserId}, UserId: {UserId}, Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}, Active: {Active}",
                clientId, processId, managerUserId, userId, page, pageSize, search, sortBy, sortDirection, active);

            var result = await service.GetGridAsync(
                clientId, processId, managerUserId, userId, page, pageSize,
                search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }
    }

}
