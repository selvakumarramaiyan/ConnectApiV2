using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Connect.API.Extensions;


namespace Connect.API.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    
    [ApiController]
    public class ProcessController(IProcessService processService, ILogger<ProcessController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : 0;
        private string ActorUsername => User.FindFirst("UniqueName")?.Value ?? string.Empty;

        [HttpPost]
        public async Task<IActionResult> UpsertAsync([FromBody] ProcessRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | UpsertAsync | Request received. Id: {Id}", request.Id);

            var result = await processService.UpsertAsync(request, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | Request received. IncludeInactive: {IncludeInactive}", includeInactive);

            var result = await processService.GetAllAsync(includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute, Range(1, int.MaxValue)] int id, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Request received. Id: {Id}", id);

            var result = await processService.GetByIdAsync(id, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, Range(1, int.MaxValue)] int id,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | DeleteAsync | Request received. Id: {Id}", id);

            var result = await processService.DeleteAsync(id, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }
    }
}
