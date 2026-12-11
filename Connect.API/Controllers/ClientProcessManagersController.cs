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
        [Route("api/client-process-managers")]
        [Produces("application/json")]
        public class ClientProcessManagersController(IClientProcessManagerService service) : ControllerBase
        {
            private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
            private string Username => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;

        /// <summary>List mappings with optional filters.</summary>
        [HttpGet]
            public async Task<IActionResult> GetAllAsync( [FromQuery] int? clientId,[FromQuery] int? processId,[FromQuery] int? managerUserId,[FromQuery] int? userId,[FromQuery] bool? active,CancellationToken ct)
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
        }
    
}
