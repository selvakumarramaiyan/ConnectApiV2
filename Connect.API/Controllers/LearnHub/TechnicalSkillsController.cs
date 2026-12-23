using Connect.API.Extensions;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers.LearnHub
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechnicalSkillsController(
        ITechnicalSkillsProcessService processService,
        ITechnicalSkillsModuleService moduleService,
        ITechnicalSkillsTrainingGridService trainingGridService,
        ITechnicalSkillsSubmoduleGridService submoduleGridService,
        ITechnicalSkillsSubmoduleService submoduleService,
        ITechnicalSkillsCourseGridService courseGridService,
        ITechnicalSkillsCourseService courseService,
        ILogger<TechnicalSkillsController> logger) : ControllerBase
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
        public async Task<IActionResult> SaveProcess([FromBody] TechnicalSkillsProcessRequestDto request, CancellationToken cancellationToken)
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
        public async Task<IActionResult> SaveModule([FromBody] TechnicalSkillsModuleRequestDto request, CancellationToken cancellationToken)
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
        [Authorize]
        [HttpGet("processes/grid")]
        public Task<IActionResult> GetProcessGridAsync(
            [FromQuery] TechnicalSkillsTrainingGridRequestDto request,
            CancellationToken cancellationToken)
            => LoadTrainingGridAsync<TechnicalSkillsProcessResponseDto>(
                "PROCESS", request, cancellationToken);

        [Authorize]
        [HttpGet("modules/grid")]
        public Task<IActionResult> GetModuleGridAsync(
            [FromQuery] TechnicalSkillsTrainingGridRequestDto request,
            CancellationToken cancellationToken)
            => LoadTrainingGridAsync<TechnicalSkillsModuleResponseDto>(
                "MODULE", request, cancellationToken);

        [Authorize]
        [HttpGet("submodules/grid")]
        public async Task<IActionResult> GetSubmoduleGridAsync(
            [FromQuery] TechnicalSkillsSubmoduleGridRequestDto request,
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            var canManage = User.IsInRole("500") ||
                            User.IsInRole("507");

            logger.LogInformation(
                "STEP:[1] | GetSubmoduleGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Page: {Page} | PageSize: {PageSize} | ProcessId: {ProcessId} | ModuleVId: {ModuleVId}",
                ActorUserId,
                System.Diagnostics.Activity.Current?.TraceId.ToString(),
                request.Page,
                request.PageSize,
                request.ProcessId,
                request.ModuleVId);

            var result = await submoduleGridService.GetGridAsync(
                request,
                ActorUserId,
                canManage,
                cancellationToken);

            return result.ToActionResult();
        }

        [Authorize]
        [HttpGet("submodules/{vId:int}")]
        public async Task<IActionResult> GetSubmoduleById(
            int vId,
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            var traceId = System.Diagnostics.Activity.Current?
                .TraceId.ToString();

            logger.LogInformation(
                "STEP:[1] | GetSubmoduleById | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
                ActorUserId, traceId, vId);

            var result = await submoduleService.GetByIdAsync(
                vId,
                ActorUserId,
                cancellationToken);

            logger.LogInformation(
                "STEP:[6] | GetSubmoduleById | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
                ActorUserId, traceId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        [Authorize(Roles = "500,507")]
        [HttpPost("submodules")]
        public async Task<IActionResult> SaveSubmodule(
            [FromBody] TechnicalSkillsSubmoduleRequestDto request,
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            var traceId = System.Diagnostics.Activity.Current?
                .TraceId.ToString();

            logger.LogInformation(
                "STEP:[1] | SaveSubmodule | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId} | ProcessId: {ProcessId} | ModuleVId: {ModuleVId}",
                ActorUserId, traceId, request.VId,
                request.ProcessId, request.ModuleVId);

            var result = await submoduleService.SaveAsync(
                request,
                ActorUserId,
                cancellationToken);

            logger.LogInformation(
                "STEP:[6] | SaveSubmodule | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
                ActorUserId, traceId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        [Authorize(Roles = "500,507")]
        [HttpDelete("submodules/{vId:int}")]
        public async Task<IActionResult> DeleteSubmodule(
            int vId,
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            var traceId = System.Diagnostics.Activity.Current?
                .TraceId.ToString();

            logger.LogInformation(
                "STEP:[1] | DeleteSubmodule | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
                ActorUserId, traceId, vId);

            var result = await submoduleService.DeleteAsync(
                vId,
                ActorUserId,
                cancellationToken);

            logger.LogInformation(
                "STEP:[6] | DeleteSubmodule | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
                ActorUserId, traceId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        [Authorize(Roles = "500,507")]
        [HttpGet("courses/grid")]
        public async Task<IActionResult> GetCourseGridAsync(
            [FromQuery] TechnicalSkillsCourseGridRequestDto request,
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            var roleId = User.IsInRole("500") ? 500 :
                         User.IsInRole("507") ? 507 : 0;

            if (roleId == 0)
                return Forbid();

            var traceId = System.Diagnostics.Activity.Current?
                .TraceId.ToString();

            logger.LogInformation(
                "STEP:[1] | GetCourseGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | RoleId: {RoleId} | Page: {Page} | PageSize: {PageSize}",
                ActorUserId, traceId, roleId,
                request.Page, request.PageSize);

            var result = await courseGridService.GetGridAsync(
                request,
                ActorUserId,
                roleId,
                cancellationToken);

            logger.LogInformation(
                "STEP:[6] | GetCourseGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
                ActorUserId, traceId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        [HttpGet("courses/{vId:int}")]
        [Authorize(Roles = "500,507")]
        public async Task<IActionResult> GetCourseById(
    int vId,
    CancellationToken cancellationToken)
        {
            var traceId = System.Diagnostics.Activity.Current?.TraceId.ToString();
            var roleId = int.TryParse(User.FindFirstValue("role"), out var role)
                ? role : 0;

            logger.LogInformation(
                "STEP:[1] | GetCourseById | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
                ActorUserId, traceId, vId);

            var result = await courseService.GetByIdAsync(
                vId, ActorUserId, roleId, cancellationToken);

            logger.LogInformation(
                "STEP:[6] | GetCourseById | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
                ActorUserId, traceId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        [HttpPost("courses")]
        [Authorize(Roles = "500,507")]
        public async Task<IActionResult> CreateCourse(
            [FromBody] TechnicalSkillsCourseRequestDto request,
            CancellationToken cancellationToken)
        {
            var traceId = System.Diagnostics.Activity.Current?.TraceId.ToString();
            var roleId = int.TryParse(User.FindFirstValue("role"), out var role)
                ? role : 0;

            logger.LogInformation(
                "STEP:[1] | CreateCourse | ActorUserId: {ActorUserId} | TraceId: {TraceId} | ProcessId: {ProcessId} | ModuleVId: {ModuleVId} | SubmoduleVId: {SubmoduleVId}",
                ActorUserId, traceId, request.ProcessId,
                request.ModuleVId, request.SubmoduleVId);

            var result = await courseService.CreateAsync(
                request, ActorUserId, roleId, cancellationToken);

            logger.LogInformation(
                "STEP:[6] | CreateCourse | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
                ActorUserId, traceId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        [HttpDelete("courses/{vId:int}")]
        [Authorize(Roles = "500,507")]
        public async Task<IActionResult> DeleteCourse(
            int vId,
            CancellationToken cancellationToken)
        {
            var traceId = System.Diagnostics.Activity.Current?.TraceId.ToString();
            var roleId = int.TryParse(User.FindFirstValue("role"), out var role)
                ? role : 0;

            logger.LogInformation(
                "STEP:[1] | DeleteCourse | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
                ActorUserId, traceId, vId);

            var result = await courseService.DeleteAsync(
                vId, ActorUserId, roleId, cancellationToken);

            logger.LogInformation(
                "STEP:[6] | DeleteCourse | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
                ActorUserId, traceId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        private async Task<IActionResult> LoadTrainingGridAsync<T>(
            string gridType,
            TechnicalSkillsTrainingGridRequestDto request,
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            var canManage = User.IsInRole("500") ||
                            User.IsInRole("507");

            logger.LogInformation(
                "STEP:[1] | LoadTrainingGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Grid: {Grid} | Page: {Page} | PageSize: {PageSize}",
                ActorUserId,
                System.Diagnostics.Activity.Current?.TraceId.ToString(),
                gridType,
                request.Page,
                request.PageSize);

            var result = await trainingGridService.GetGridAsync<T>(
                gridType,
                request,
                ActorUserId,
                canManage,
                cancellationToken);

            return result.ToActionResult();
        }
    }
}
