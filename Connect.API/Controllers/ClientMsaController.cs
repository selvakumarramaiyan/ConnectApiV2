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

    [Route("api/clients/{clientId:int}/msas")]
    [ApiController]
    public class ClientMsaController(IClientMsaService clientService, ILogger<ClientMsaController> logger, IOptions<ConnectSettings> connectSettings) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
        private string ActorUsername => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;

        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientMsaInsertAsync([FromForm] ClientMsaCreateForm form, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientMsaUpsertAsync | Request received. ClientId: {ClientId}, Files: {FileCount}", clientId, form.Files.Count);

            var files = ToFiles(form.Files);
            try
            {
                var result = await clientService.ClientMsaUpsertAsync(form, files,clientId, 0,  ActorUserId, ActorUsername, cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }
        [HttpPut("{msaId:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientMsaUpdateAsync([FromRoute, Range(1, int.MaxValue)] int msaId, [FromForm] ClientMsaUpdateForm form, [FromRoute, Range(1, int.MaxValue)]  int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientMsaUpdateAsync | Request received. MsaId: {MsaId}, ClientId: {ClientId}", msaId, clientId);
            var files = form.File is null ? [] : ToFiles([form.File]);
            try
            {
                var result = await clientService.ClientMsaUpsertAsync(form, files, clientId, msaId, ActorUserId, ActorUsername, cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }
        [HttpGet("{msaId:int}")]
        public async Task<IActionResult> GetClientMsaByIdAsync([FromRoute, Range(1, int.MaxValue)] int msaId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientMsaByIdAsync | Request received. MsaId: {MsaId}", msaId);

            var result = await clientService.GetClientMsaByIdAsync(msaId, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet]
        public async Task<IActionResult> GetClientMsaByClientIdAsync([FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientMsaByClientIdAsync | Request received. ClientId: {ClientId}, IncludeInactive: {IncludeInactive}", clientId, includeInactive);

            var result = await clientService.GetClientMsaByClientIdAsync(clientId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("grid")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> GetClientMsaGridAsync(
    [FromRoute, Range(1, int.MaxValue)] int clientId,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? search = null,
    [FromQuery] string? sortBy = "CreatedDate",
    [FromQuery] string? sortDirection = "DESC",
    [FromQuery] bool includeInactive = false,
    CancellationToken cancellationToken = default)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            logger.LogInformation(
                "STEP:[1] | GetClientMsaGridAsync | " +
                "ActorUserId: {ActorUserId}, ClientId: {ClientId}, " +
                "Page: {Page}, PageSize: {PageSize}, TraceId: {TraceId}",
                ActorUserId, clientId, page, pageSize,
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

        [HttpDelete("{msaId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientMsaDeleteAsync([FromRoute, Range(1, int.MaxValue)] int msaId, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientMsaDeleteAsync | Request received. MsaId: {MsaId}, ClientId: {ClientId}", msaId, clientId);

            var result = await clientService.ClientMsaDeleteAsync(msaId, clientId, ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("{msaId:int}/file")]
        public async Task<IActionResult> GetClientMsaFileAsync([FromRoute, Range(1, int.MaxValue)] int msaId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientMsaFileAsync | Request received. MsaId: {MsaId}", msaId);

            return InlinePdf(await clientService.GetClientMsaFileAsync(msaId, cancellationToken));
        }

        //Helper methods--------------------------------------------------
        private IActionResult InlinePdf(ServiceResultInfo<ClientFileStreamDto> result)
        {
            // Not found / error: return the normal ServiceResultInfo response.
            if (result.Data is not { } file)
            {
                return result.ToActionResult();
            }

            Response.Headers.ContentDisposition = new System.Net.Mime.ContentDisposition { FileName = file.FileName, Inline = true }.ToString();
            Response.Headers.XContentTypeOptions = "nosniff";
            Response.Headers.ContentSecurityPolicy = "frame-ancestors 'self'" + connectSettings.Value.LoginUrl.TrimEnd('/');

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
