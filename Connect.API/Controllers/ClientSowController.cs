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
    [Route("api/clients/{clientId:int}/sows")]
    [ApiController]
    public class ClientSowController(IClientSowService clientService, ILogger<ClientSowController> logger , IOptions<ConnectSettings> connectSettings) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
        private string ActorUsername => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;
        [HttpGet("grid")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> GetClientSowGridAsync(
    [FromRoute, Range(1, int.MaxValue)] int clientId,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery, StringLength(200)] string? search = null,
    [FromQuery, StringLength(50)] string? sortBy = "CreatedDate",
    [FromQuery] string? sortDirection = "DESC",
    [FromQuery] bool includeInactive = false,
    [FromQuery] int? processId = null,
    CancellationToken cancellationToken = default)
        {
            if (ActorUserId <= 0)
            {
                return Unauthorized();
            }

            logger.LogInformation(
                "STEP:[1] | GetClientSowGridAsync | " +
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
                processId,
                cancellationToken);

            return result.ToActionResult();
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSowInsertAsync([FromForm] ClientSowCreateForm form, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientSowUpsertAsync | Request received. ClientId: {ClientId}, Files: {FileCount}", clientId, form.Files.Count);


            var files = ToFiles(form.Files);
            try
            {
                var result = await clientService.ClientSowUpsertAsync(form, files, clientId, 0, ActorUserId, ActorUsername, cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }
        [HttpPut("{sowId:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSowUpdateAsync([FromRoute, Range(1, int.MaxValue)] int sowId, [FromForm] ClientSowUpdateForm form, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientSowUpdateAsync | Request received. SowId: {SowId}, ClientId: {ClientId}", sowId, clientId);



            var files = form.File is null ? [] : ToFiles([form.File]);
            try
            {
                var result = await clientService.ClientSowUpsertAsync(form, files, clientId,sowId, ActorUserId, ActorUsername, cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }
        [HttpGet("{sowId:int}")]
        public async Task<IActionResult> GetClientSowByIdAsync([FromRoute, Range(1, int.MaxValue)] int sowId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientSowByIdAsync | Request received. SowId: {SowId}", sowId);

            var result = await clientService.GetClientSowByIdAsync(sowId, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet]
        public async Task<IActionResult> GetClientSowByClientIdAsync([FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery, Range(1, int.MaxValue)] int? processId = null, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientSowByClientIdAsync | Request received. ClientId: {ClientId}, ProcessId: {ProcessId}, IncludeInactive: {IncludeInactive}", clientId, processId, includeInactive);

            var result = await clientService.GetClientSowByClientIdAsync(clientId, processId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }
        [HttpDelete("{sowId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSowDeleteAsync([FromRoute, Range(1, int.MaxValue)] int sowId, [FromRoute, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientSowDeleteAsync | Request received. SowId: {SowId}, ClientId: {ClientId}", sowId, clientId);

            var result = await clientService.ClientSowDeleteAsync(sowId, clientId, ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("{sowId:int}/file")]
        public async Task<IActionResult> GetClientSowFileAsync([FromRoute, Range(1, int.MaxValue)] int sowId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientSowFileAsync | Request received. SowId: {SowId}", sowId);

            return InlinePdf(await clientService.GetClientSowFileAsync(sowId, cancellationToken));
        }


        //helper methods-------------------------------------------------------------------
        private IActionResult InlinePdf(ServiceResultInfo<ClientFileStreamDto> result)
        {
            // Not found / error: return the normal ServiceResultInfo response.
            if (result.Data is not { } file)
            {
                return result.ToActionResult();
            }

            Response.Headers.ContentDisposition = new System.Net.Mime.ContentDisposition { FileName = file.FileName, Inline = true }.ToString();
            Response.Headers.XContentTypeOptions = "nosniff";
            Response.Headers.ContentSecurityPolicy = "frame-ancestors 'self'"+ connectSettings.Value.LoginUrl.TrimEnd('/');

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
