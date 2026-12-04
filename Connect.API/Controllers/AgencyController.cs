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
    public class AgencyController(IAgencyService agencyService, ILogger<AgencyController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

        [HttpGet("grid")]
        public async Task<IActionResult> GetGridAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortBy = "AgencyName",
            [FromQuery] string? sortDirection = "asc", [FromQuery] bool? active = true, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetGridAsync | ActorUserId: {ActorUserId}, Page: {Page}, PageSize: {PageSize}, Search: {Search}",
                ActorUserId, page, pageSize, search);

            var result = await agencyService.GetGridAsync(page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            logger.LogInformation("STEP:[2] | GetGridAsync | ActorUserId: {ActorUserId}, Success: {Success}", ActorUserId, result.Success);

            return result.ToActionResult();
        }

        [HttpGet("{agencyId:int}")]
        public async Task<IActionResult> GetById(int agencyId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetById | ActorUserId: {ActorUserId}, AgencyId: {AgencyId}", ActorUserId, agencyId);

            var result = await agencyService.GetByIdAsync(agencyId, cancellationToken);

            logger.LogInformation("STEP:[2] | GetById | ActorUserId: {ActorUserId}, Success: {Success}", ActorUserId, result.Success);

            return result.ToActionResult();
        }

        [HttpPost]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> Save([FromBody] AgencySaveRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | Save | ActorUserId: {ActorUserId}, AgencyId: {AgencyId}", ActorUserId, request?.AgencyID);

            var result = await agencyService.SaveAsync(request!, cancellationToken);

            logger.LogInformation("STEP:[2] | Save | ActorUserId: {ActorUserId}, AgencyId: {AgencyId}, Success: {Success}",
                ActorUserId, request?.AgencyID, result.Success);

            return result.ToActionResult();
        }

        [HttpDelete("{agencyId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> Delete(int agencyId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | Delete | ActorUserId: {ActorUserId}, AgencyId: {AgencyId}", ActorUserId, agencyId);

            var result = await agencyService.DeleteAsync(agencyId, cancellationToken);

            logger.LogInformation("STEP:[2] | Delete | ActorUserId: {ActorUserId}, AgencyId: {AgencyId}, Success: {Success}",
                ActorUserId, agencyId, result.Success);

            return result.ToActionResult();
        }
    }
}
