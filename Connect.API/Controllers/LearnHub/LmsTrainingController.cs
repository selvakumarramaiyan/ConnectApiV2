using Connect.API.Extensions;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers.LearnHub
{
    [Route("api/[controller]")]
    [ApiController]
    public class LmsTrainingController(ILmsTrainingProcessService processService, ILmsTrainingModuleService moduleService,
        ILogger<LmsTrainingController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

        [HttpGet("processes")]
        public async Task<IActionResult> GetProcesses(CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetProcesses | ActorUserId: {ActorUserId}", ActorUserId);
            var result = await processService.GetAllAsync(cancellationToken);
            return result.ToActionResult();
        }

        [HttpGet("processes/{vId:int}")]
        public async Task<IActionResult> GetProcessById(int vId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetProcessById | ActorUserId: {ActorUserId}, VId: {VId}", ActorUserId, vId);
            var result = await processService.GetByIdAsync(vId, cancellationToken);
            return result.ToActionResult();
        }

        [HttpPost("processes")]
        [Authorize(Roles = "500,507")]
        public async Task<IActionResult> SaveProcess([FromBody] SaveLmsTrainingProcessRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | SaveProcess | ActorUserId: {ActorUserId}, VId: {VId}", ActorUserId, request?.VId);
            var result = await processService.SaveAsync(request!, cancellationToken);
            return result.ToActionResult();
        }

        [HttpDelete("processes/{vId:int}")]
        [Authorize(Roles = "500,507")]
        public async Task<IActionResult> DeleteProcess(int vId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | DeleteProcess | ActorUserId: {ActorUserId}, VId: {VId}", ActorUserId, vId);
            var result = await processService.DeleteAsync(vId, cancellationToken);
            return result.ToActionResult();
        }

        [HttpGet("modules")]
        public async Task<IActionResult> GetModules([FromQuery] int? processId = null, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetModules | ActorUserId: {ActorUserId}, ProcessId: {ProcessId}", ActorUserId, processId);
            var result = await moduleService.GetAllAsync(processId, cancellationToken);
            return result.ToActionResult();
        }

        [HttpGet("modules/{vId:int}")]
        public async Task<IActionResult> GetModuleById(int vId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetModuleById | ActorUserId: {ActorUserId}, VId: {VId}", ActorUserId, vId);
            var result = await moduleService.GetByIdAsync(vId, cancellationToken);
            return result.ToActionResult();
        }

        [HttpPost("modules")]
        [Authorize(Roles = "500,507")]
        public async Task<IActionResult> SaveModule([FromBody] SaveLmsTrainingModuleRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | SaveModule | ActorUserId: {ActorUserId}, VId: {VId}, ProcessId: {ProcessId}",
                ActorUserId, request?.VId, request?.ProcessTraining);
            var result = await moduleService.SaveAsync(request!, cancellationToken);
            return result.ToActionResult();
        }

        [HttpDelete("modules/{vId:int}")]
        [Authorize(Roles = "500,507")]
        public async Task<IActionResult> DeleteModule(int vId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | DeleteModule | ActorUserId: {ActorUserId}, VId: {VId}", ActorUserId, vId);
            var result = await moduleService.DeleteAsync(vId, cancellationToken);
            return result.ToActionResult();
        }
    }
}
