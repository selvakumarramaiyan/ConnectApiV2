using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    public class CapaErrorsController(ICapaErrorsService capaService) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
   
        [HttpGet("CapaError")]
        public async Task<IActionResult> GetCapaErrorAllAsync([FromQuery] string type = "All", [FromQuery] int? errorId = null, CancellationToken cancellationToken = default)
        {
            var result = await capaService.GetCapaErrorAllAsync(
                type,
                errorId,
                cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("CapaError/{id:int}")]
        public async Task<IActionResult> GetCapaErrorByIdAsync(int id, CancellationToken cancellationToken)
        {
            var result = await capaService.GetCapaErrorByIdAsync(id, cancellationToken);

            return result.ToActionResult();
        }
        [HttpPost("CapaError")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> UpsertAsync([FromBody] CAPAErrorMasterRequestDto request, CancellationToken cancellationToken)
        {
            var result = await capaService.CapaErrorUpsertAsync(request, ActorUserId, cancellationToken);
            return result.ToActionResult();
        }
        [HttpDelete("CapaError/{id:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var result = await capaService.CapaErrorDeleteAsync(id, cancellationToken);
            return result.ToActionResult();
        }
    }
}
