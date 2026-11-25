using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Connect.API.Controllers
{
    [AllowAnonymous]
    [Route("api/miscellaneous")]
    [ApiController]
    public class MiscellaneousMasterController(IMiscellaneousMasterService miscellaneousMasterService, ILogger<MiscellaneousMasterController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : 0;
        [HttpPost]
        //[Authorize(Roles = "500")]
        public async Task<IActionResult> UpsertAsync([FromBody] MiscellaneousMasterRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | UpsertAsync | Request received. MiscellaneousId: {MiscellaneousId}", request.MiscellaneousId);

            var result = await miscellaneousMasterService.UpsertAsync(request,  ActorUserId, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery, StringLength(100)] string? masterType = null,[FromQuery] bool includeInactive = false,CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | Request received. MasterType: {MasterType}, IncludeInactive: {IncludeInactive}", masterType, includeInactive);

            var result = await miscellaneousMasterService.GetAllAsync(masterType, includeInactive, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("{id:int}")]
       // [Authorize(Roles = "500")]
        public async Task<IActionResult> GetByIdAsync([FromRoute, Range(1, int.MaxValue)] int id, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Request received. Id: {Id}", id);

            var result = await miscellaneousMasterService.GetByIdAsync(id, cancellationToken);

            return result.ToActionResult();
        }
        [HttpDelete("{id:int}")]
        //[Authorize(Roles = "500")]
        public async Task<IActionResult> DeleteAsync([FromRoute, Range(1, int.MaxValue)] int id ,CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | DeleteAsync | Request received. Id: {Id}", id);

            var result = await miscellaneousMasterService.DeleteAsync(id, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }
    }
}
