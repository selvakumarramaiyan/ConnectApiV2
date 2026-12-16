using Connect.API.Extensions;
using Connect.Application.Common.Models;
using Connect.Application.Common.Settings;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{

    [Route("api/clients/{clientId:int}/sops")]
    [ApiController]
    public class ClientSopController(IClientSopService clientService, ILogger<ClientSopController> logger, IOptions<ConnectSettings> connectSettings) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
        private string ActorUsername => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;

        [HttpGet("grid")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> GetClientSopGridAsync(
    [FromRoute, Range(1, int.MaxValue)] int clientId,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery, StringLength(200)] string? search = null,
    [FromQuery, StringLength(50)] string? sortBy = "CreatedDate",
    [FromQuery] string? sortDirection = "DESC",
    [FromQuery] bool includeInactive = false,
    CancellationToken cancellationToken = default)
        {
            if (ActorUserId <= 0)
            {
                return Unauthorized();
            }

            logger.LogInformation(
                "STEP:[1] | GetClientSopGridAsync | " +
                "ActorUserId: {ActorUserId}, ClientId: {ClientId}, " +
                "Page: {Page}, PageSize: {PageSize}, TraceId: {TraceId}",
                ActorUserId,
                clientId,
                page,
                pageSize,
                HttpContext.TraceIdentifier);

            var result = await clientService.GetGridAsync(
                clientId,
                page,
                pageSize,
                search,
                sortBy,
                sortDirection,
                includeInactive,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSopInsertAsync([FromForm] ClientSopCreateForm form, [FromRoute, Range(1, int.MaxValue)] int clientId , CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | ClientSopUpsertAsync | Request received. ClientId: {ClientId}, Files: {FileCount}",
                clientId, form.Files.Count);

            var files = ToFiles(form.Files);

            try
            {
                var result = await clientService.ClientSopUpsertAsync(form, files, clientId, 0, ActorUserId, ActorUsername, cancellationToken);

                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files)
                    await file.Content.DisposeAsync();
            }
        }
        [HttpPut("{sopId:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSopUpdateAsync([FromRoute, Range(1, int.MaxValue)] int sopId,[FromForm] ClientSopUpdateForm form, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | ClientSopUpdateAsync | Request received. SopId: {SopId}, ClientId: {ClientId}",
                sopId, clientId);

            var files = form.File is null
                ? []
                : ToFiles([form.File]);

            try
            {
                var result = await clientService.ClientSopUpsertAsync(form,files,clientId,sopId,ActorUserId,ActorUsername,cancellationToken);

                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files)
                    await file.Content.DisposeAsync();
            }
        }
        [HttpGet("{sopId:int}")]
        public async Task<IActionResult> GetClientSopByIdAsync([FromRoute, Range(1, int.MaxValue)] int sopId, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientSopByIdAsync | Request received. SopId: {SopId}",
                sopId);

            var result = await clientService.GetClientSopByIdAsync(
                sopId,
                cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet]
        public async Task<IActionResult> GetClientSopByClientIdAsync([FromRoute, Range(1, int.MaxValue)] int clientId,[FromQuery] bool includeInactive = false,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientSopByClientIdAsync | Request received. ClientId: {ClientId}, IncludeInactive: {IncludeInactive}",
                clientId, includeInactive);

            var result = await clientService.GetClientSopByClientIdAsync(clientId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }
        [HttpDelete("{sopId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSopDeleteAsync([FromRoute, Range(1, int.MaxValue)] int sopId, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | ClientSopDeleteAsync | Request received. SopId: {SopId}, ClientId: {ClientId}",
                sopId, clientId);

            var result = await clientService.ClientSopDeleteAsync(sopId, clientId, ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("{sopId:int}/file")]
        public async Task<IActionResult> GetClientSopFileAsync([FromRoute, Range(1, int.MaxValue)] int sopId, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientSopFileAsync | Request received. SopId: {SopId}",
                sopId);

            return InlinePdf(
                await clientService.GetClientSopFileAsync(
                    sopId,
                    cancellationToken));
        }
        //Helper Method -----------------------------------------------------------
        private IActionResult InlinePdf(ServiceResultInfo<ClientFileStreamDto> result)
        {
            // Not found / error: return the normal ServiceResultInfo response.
            if (result.Data is not { } file)
            {
                return result.ToActionResult();
            }

            Response.Headers.ContentDisposition = new System.Net.Mime.ContentDisposition { FileName = file.FileName, Inline = true }.ToString();
            Response.Headers.XContentTypeOptions = "nosniff";
            Response.Headers.ContentSecurityPolicy = "frame-ancestors 'self'"+connectSettings.Value.LoginUrl.TrimEnd('/');

            return File(file.Content, "application/pdf", enableRangeProcessing: true);
        }
        private static List<ClientFileDto> ToFiles(IEnumerable<IFormFile> files) =>
                files.Select(f => new ClientFileDto
                {
                    FileName = Path.GetFileName(f.FileName),
                    Content = f.OpenReadStream()
                }).ToList();

    }
}
