using Connect.API.Extensions;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers.LearnHub
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoftSkillsController : ControllerBase
    {
        private readonly ISoftSkillsProcessService _processService;
        private readonly ISoftSkillsModuleService _moduleService;
        private readonly ISoftSkillsSubprocessService _subprocessService;
        private readonly ISoftSkillsSidebarService _sidebarService;
        private readonly ISoftSkillsSlideService _slideService;
        private readonly ILogger<SoftSkillsController> _logger;
        private readonly ISoftSkillsTrainingGridService _trainingGridService;

        public SoftSkillsController(ISoftSkillsProcessService processService,
            ISoftSkillsModuleService moduleService,
            ISoftSkillsSidebarService sidebarService,
            ILogger<SoftSkillsController> logger,
            ISoftSkillsSlideService slideService,
            ISoftSkillsSubprocessService subprocessService,
            ISoftSkillsTrainingGridService trainingGridService)
        {
            _processService = processService;
            _moduleService = moduleService;
            _logger = logger;
            _sidebarService = sidebarService;
            _slideService = slideService;
            _subprocessService = subprocessService;
            _trainingGridService = trainingGridService;
        }

        [HttpGet("processes")]
        public async Task<IActionResult> GetProcesses(CancellationToken cancellationToken)
        {
            _logger.LogInformation("START | {Operation} | Fetching Soft Skills processes.",
                nameof(GetProcesses));

            var result = await _processService.GetProcessesAsync(cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation(
                "END | {Operation} | StatusCode: {StatusCode}",
                nameof(GetProcesses),
                HttpContext.Response.StatusCode == 200
                    ? (response as ObjectResult)?.StatusCode
                    : HttpContext.Response.StatusCode);

            return response;
        }

        [HttpGet("processes/grid")]
        public async Task<IActionResult> GetProcessGridAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null,
            [FromQuery] string? sortBy = "Training", [FromQuery] string? sortDirection = "DESC", [FromQuery] bool? active = null, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "STEP:[1] | GetProcessGridAsync | Page: {Page}, PageSize: {PageSize}",
                page, pageSize);

            var result = await _trainingGridService.GetGridAsync<SoftSkillsProcessGridDto>("PROCESS", page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost("processes")]
        [Authorize(Roles = "500, 507")]
        public async Task<IActionResult> SaveProcess([FromBody] SoftSkillsProcessRequestDto request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "START | {Operation} | VId: {VId} | IsCreated: {IsCreated}",
                nameof(SaveProcess),
                request.VId,
                request.VId == 0);

            var result = await _processService.SaveProcessAsync(request, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation(
                "END | {Operation} | VId: {VId} | StatusCode: {StatusCode}",
                nameof(SaveProcess),
                request.VId,
                (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpGet("modules")]
        public async Task<IActionResult> GetModules(CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "START | {Operation} | Fetching Soft Skills modules.",
                nameof(GetModules));

            var result = await _moduleService.GetModulesAsync(cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation(
                "END | {Operation} | StatusCode: {StatusCode}",
                nameof(GetModules),
                (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpGet("modules/grid")]
        public async Task<IActionResult> GetModuleGridAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortBy = "Training",
            [FromQuery] string? sortDirection = "DESC", [FromQuery] bool? active = null, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("STEP:[1] | GetModuleGridAsync | Page: {Page}, PageSize: {PageSize}", page, pageSize);

            var result = await _trainingGridService.GetGridAsync<SoftSkillsModuleGridDto>("MODULE", page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost("modules")]
        [Authorize(Roles = "500, 507")]
        public async Task<IActionResult> SaveModule([FromBody] SoftSkillsModuleRequestDto request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "START | {Operation} | VId: {VId} | ProcessId: {ProcessId}",
                nameof(SaveModule),
                request?.VId,
                request?.ProcessId);

            var result = await _moduleService.SaveModuleAsync(request!, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation(
                "END | {Operation} | StatusCode: {StatusCode}",
                nameof(SaveModule),
                (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpGet("subprocesses")]
        public async Task<IActionResult> GetSubprocesses(CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "START | {Operation} | Fetching Soft Skills subprocesses.",
                nameof(GetSubprocesses));

            var result = await _subprocessService.GetSubprocessesAsync(cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation(
                "END | {Operation} | StatusCode: {StatusCode}",
                nameof(GetSubprocesses),
                (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpGet("subprocesses/grid")]
        public async Task<IActionResult> GetSubprocessGridAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortBy = "Training",
            [FromQuery] string? sortDirection = "DESC", [FromQuery] bool? active = null, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("STEP:[1] | GetSubprocessGridAsync | Page: {Page}, PageSize: {PageSize}", page, pageSize);

            var result = await _trainingGridService.GetGridAsync<SoftSkillsSubprocessGridDto>("SUBPROCESS", page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("subprocesses/modules/{processId:int}")]
        public async Task<IActionResult> GetModulesByProcess(int processId, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "START | {Operation} | ProcessId: {ProcessId}",
                nameof(GetModulesByProcess),
                processId);

            var result = await _subprocessService.GetModulesByProcessAsync(processId, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation(
                "END | {Operation} | ProcessId: {ProcessId} | StatusCode: {StatusCode}",
                nameof(GetModulesByProcess),
                processId,
                (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpPost("subprocesses")]
        [Authorize(Roles = "500, 507")]
        public async Task<IActionResult> SaveSubprocess([FromBody] SoftSkillsSubprocessRequestDto request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "START | {Operation} | VId: {VId} | ProcessId: {ProcessId} | ModuleId: {ModuleId}",
                nameof(SaveSubprocess),
                request?.VId,
                request?.ProcessId,
                request?.ModuleId);

            var result = await _subprocessService.SaveSubprocessAsync(request!, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation(
                "END | {Operation} | StatusCode: {StatusCode}",
                nameof(SaveSubprocess),
                (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpGet("sidebar")]
        public async Task<IActionResult> GetSidebar(CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "START | {Operation} | Fetching Soft Skills sidebar.",
                nameof(GetSidebar));

            var result = await _sidebarService.GetSidebarAsync(cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation(
                "END | {Operation} | StatusCode: {StatusCode}",
                nameof(GetSidebar),
                (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpDelete("processes/{vId:int}")]
        [Authorize(Roles = "500, 507")]
        public async Task<IActionResult> DeleteProcess([FromRoute] int vId, CancellationToken cancellationToken)
        {
            const string operationName = nameof(DeleteProcess);

            _logger.LogInformation(
                "START | {Operation} | VId: {VId}",
                operationName,
                vId);

           // var result = await _processService.DeleteProcessAsync(vId, cancellationToken);
            var result = await _processService.DeleteAsync("PROCESS", vId, cancellationToken); 

            var response = result.ToActionResult();

            _logger.LogInformation(
                "END | {Operation} | VId: {VId} | StatusCode: {StatusCode}",
                operationName,
                vId,
                (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpDelete("modules/{vId:int}")]
        [Authorize(Roles = "500, 507")]
        public async Task<IActionResult> DeleteModule([FromRoute] int vId, CancellationToken cancellationToken)
        {
            const string operationName = nameof(DeleteModule);

            _logger.LogInformation("START | {Operation} | VId: {VId}", operationName, vId);

           // var result = await _moduleService.DeleteModuleAsync(vId, cancellationToken);
            var result = await _processService.DeleteAsync("MODULE", vId, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | VId: {VId} | StatusCode: {StatusCode}",
                operationName, vId, (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpDelete("subprocesses/{vId:int}")]
        [Authorize(Roles = "500, 507")]
        public async Task<IActionResult> DeleteSubprocess([FromRoute] int vId, CancellationToken cancellationToken)
        {
            const string operationName = nameof(DeleteSubprocess);

            _logger.LogInformation("START | {Operation} | VId: {VId}", operationName, vId);

           // var result = await _subprocessService.DeleteSubprocessAsync(vId, cancellationToken);
            var result = await _processService.DeleteAsync("SUBPROCESS", vId, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | VId: {VId} | StatusCode: {StatusCode}",
                operationName, vId, (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpGet("email-etiquette/slides")]
        public async Task<IActionResult> GetEmailEtiquetteSlides(CancellationToken cancellationToken)
        {
            const string operationName = nameof(GetEmailEtiquetteSlides);

            _logger.LogInformation("START | {Operation} | Fetching Email Etiquette slides.", operationName);

            var result = await _slideService.GetEmailEtiquetteSlidesAsync(cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | StatusCode: {StatusCode}", operationName,
                (response as ObjectResult)?.StatusCode);

            return response;
        }

        [HttpGet("usa-introduction/slides")]
        public async Task<IActionResult> GetUsaIntroductionSlides(CancellationToken cancellationToken)
        {
            const string operationName = nameof(GetUsaIntroductionSlides);

            _logger.LogInformation("START | {Operation} | Fetching USA Introduction slides.", operationName);

            var result = await _slideService.GetUsaIntroductionSlidesAsync(cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | StatusCode: {StatusCode}", operationName,
                (response as ObjectResult)?.StatusCode);

            return response;
        }
    }
}
