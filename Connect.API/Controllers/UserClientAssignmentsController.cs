using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [ApiController]
    [Route("api/user-client-assignments")]
    [Produces("application/json")]
    public class UserClientAssignmentsController(IUserClientAssignService service) : ControllerBase
    {
        private string Username => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;

        /// <summary>List assignments with optional filters.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] int? userId, [FromQuery] int? clientId, [FromQuery] bool? active,CancellationToken ct)
            => (await service.GetAllAsync(userId, clientId, active, ct)).ToActionResult();

        /// <summary>Get one assignment by id.</summary>
        [HttpGet("{id:int:min(1)}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id, CancellationToken ct)
            => (await service.GetByIdAsync(id, ct)).ToActionResult();

        /// <summary>Create (Id = 0) or update (Id > 0) an assignment.</summary>
        [HttpPost]
        [Authorize(Roles = "500,505")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpsertAsync([FromBody] UserClientsAssignRequestDto request, CancellationToken ct)
            => (await service.UpsertAsync(request, Username, ct)).ToActionResult();

        /// <summary>Delete (deactivate) an assignment.</summary>
        [HttpDelete("{id:int:min(1)}")]
        [Authorize(Roles = "500")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken ct)
            => (await service.DeleteAsync(id, ct)).ToActionResult();
    }
}