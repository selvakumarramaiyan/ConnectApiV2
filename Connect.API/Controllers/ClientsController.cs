using Connect.API.Extensions;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController(IClientService clientService, ILogger<ClientsController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
        private string ActorUsername => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;

        [HttpPost]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> UpsertAsync([FromBody] ClientDemographicsRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | UpsertAsync | Request received. ClientId: {ClientId}", request.ClientId);

            var result = await clientService.UpsertAsync(request,ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{clientId:int}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Request received. ClientId: {ClientId}", clientId);

            var result = await clientService.GetByIdAsync(clientId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("{clientId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientDeleteAsync( [FromRoute] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientDeleteAsync | Request received. ClientId: {ClientId}",  clientId);

            var result = await clientService.ClientDeleteAsync(clientId, ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet]
        //[AllowAnonymous]
        [Authorize(Roles = "500 , 504 , 505")]
        public async Task<IActionResult> GetAllAsync( [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null,  [FromQuery] string? sortBy = "ClientName",[FromQuery] string? sortDirection = "asc",  CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetAllAsync | Request received. Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                page, pageSize, search, sortBy, sortDirection);

            var result = await clientService.GetGridAsync(page, pageSize, search, sortBy, sortDirection, cancellationToken);

            return result.ToActionResult();
        }

        // ---------- Client contacts ----------

        [HttpPost("contacts")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientContactUpsertAsync([FromBody] ClientContactRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientContactUpsertAsync | Request received. Ccid: {Ccid}, ClientId: {ClientId}", request.Ccid, request.ClientId);

            var result = await clientService.ClientContactUpsertAsync(request, ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("contacts/{ccid:int}")]
        public async Task<IActionResult> GetClientContactByIdAsync([FromRoute] int ccid, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientContactByIdAsync | Request received. Ccid: {Ccid}", ccid);

            var result = await clientService.GetClientContactByIdAsync(ccid, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{clientId:int}/contacts")]
        public async Task<IActionResult> GetClientContactByClientIdAsync([FromRoute] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientContactByClientIdAsync | Request received. ClientId: {ClientId}", clientId);

            var result = await clientService.GetClientContactByClientIdAsync(clientId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("contacts/{ccid:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientContactDeleteAsync([FromRoute] int ccid, [FromQuery] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientContactDeleteAsync | Request received. Ccid: {Ccid}, ClientId: {ClientId}", ccid, clientId);

            var result = await clientService.ClientContactDeleteAsync(ccid, clientId, ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }

        // ---------- Client Process Assign ----------
        [HttpPost("processes")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientCompiledUpsertAsync([FromBody] ClientProcessRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientCompiledUpsertAsync | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}", request.CompiledId, request.ClientId);

            var result = await clientService.ClientCompiledUpsertAsync(request,ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("processes/{compiledId:int}")]
        public async Task<IActionResult> GetClientCompiledByIdAsync([FromRoute, Range(1, int.MaxValue)] int compiledId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledByIdAsync | Request received. CompiledId: {CompiledId}", compiledId);

            var result = await clientService.GetClientCompiledByIdAsync(compiledId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{clientId:int}/processes")]
        [Authorize(Roles = "500 , 504 , 505")]
        public async Task<IActionResult> GetClientCompiledByClientIdAsync( [FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledByClientIdAsync | Request received. ClientId: {ClientId}, IncludeInactive: {IncludeInactive}", clientId, includeInactive);

            var result = await clientService.GetClientCompiledByClientIdAsync(clientId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("processes/{compiledId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientCompiledDeleteAsync( [FromRoute, Range(1, int.MaxValue)] int compiledId, [FromQuery, Range(1, int.MaxValue)] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientCompiledDeleteAsync | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}", compiledId, clientId);

            var result = await clientService.ClientCompiledDeleteAsync(compiledId, clientId, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        // ---------- Client SubProcess Assign ----------
        [HttpPost("subprocesses")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientCompiledSubProcessUpsertAsync([FromBody] ClientSubProcessRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientCompiledSubProcessUpsertAsync | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}, ParentId: {ParentId}", request.CompiledId, request.ClientId, request.ParentId);

            var result = await clientService.ClientCompiledSubProcessUpsertAsync(request, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("subprocesses/{compiledId:int}")]
        public async Task<IActionResult> GetClientCompiledSubProcessByIdAsync([FromRoute, Range(1, int.MaxValue)] int compiledId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledSubProcessByIdAsync | Request received. CompiledId: {CompiledId}", compiledId);

            var result = await clientService.GetClientCompiledSubProcessByIdAsync(compiledId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{clientId:int}/subprocesses")]
        public async Task<IActionResult> GetClientCompiledSubProcessByClientIdAsync([FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery, Range(1, int.MaxValue)] int? parentId = null, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientCompiledSubProcessByClientIdAsync | Request received. ClientId: {ClientId}, ParentId: {ParentId}, IncludeInactive: {IncludeInactive}", clientId, parentId, includeInactive);

            var result = await clientService.GetClientCompiledSubProcessByClientIdAsync(clientId, parentId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("subprocesses/{compiledId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientCompiledSubProcessDeleteAsync( [FromRoute, Range(1, int.MaxValue)] int compiledId, [FromQuery, Range(1, int.MaxValue)] int clientId,CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientCompiledSubProcessDeleteAsync | Request received. CompiledId: {CompiledId}, ClientId: {ClientId}", compiledId, clientId);

            var result = await clientService.ClientCompiledDeleteAsync(compiledId, clientId, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        // ---------- Client Activities Assign ----------
        [HttpPost("activities")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientActivityUpsertAsync([FromBody] ClientActivityRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientActivityUpsertAsync | Request received. Aid: {Aid}, ClientId: {ClientId}", request.Aid, request.ClientId);

            var result = await clientService.ClientActivityUpsertAsync(request, ActorUserId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("activities/{aid:int}")]
        public async Task<IActionResult> GetClientActivityByIdAsync([FromRoute, Range(1, int.MaxValue)] int aid, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientActivityByIdAsync | Request received. Aid: {Aid}", aid);

            var result = await clientService.GetClientActivityByIdAsync(aid, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{clientId:int}/activities")]
        public async Task<IActionResult> GetClientActivityByClientIdAsync( [FromRoute, Range(1, int.MaxValue)] int clientId,[FromQuery, Range(1, int.MaxValue)] int? processId = null, [FromQuery, Range(1, int.MaxValue)] int? subProcessId = null, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientActivityByClientIdAsync | Request received. ClientId: {ClientId}, ProcessId: {ProcessId}, SubProcessId: {SubProcessId}, IncludeInactive: {IncludeInactive}",
                clientId, processId, subProcessId, includeInactive);

            var result = await clientService.GetClientActivityByClientIdAsync(clientId, processId, subProcessId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("activities/{aid:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientActivityDeleteAsync([FromRoute, Range(1, int.MaxValue)] int aid,[FromQuery, Range(1, int.MaxValue)] int clientId, [FromQuery, Range(1, int.MaxValue)] int userId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientActivityDeleteAsync | Request received. Aid: {Aid}, ClientId: {ClientId}", aid, clientId);

            var result = await clientService.ClientActivityDeleteAsync(aid, clientId, userId, cancellationToken);

            return result.ToActionResult();
        }

        // ---------- Client Document Assign ----------
        [HttpPost("sows")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSowUpsertAsync([FromForm] ClientSowCreateForm form, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientSowUpsertAsync | Request received. ClientId: {ClientId}, Files: {FileCount}", form.ClientId, form.Files.Count);


            var files = ToFiles(form.Files);
            try
            {
                var result = await clientService.ClientSowUpsertAsync(form, files, 0, ActorUserId, ActorUsername, cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }

        [HttpPut("sows/{sowId:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSowUpdateAsync([FromRoute, Range(1, int.MaxValue)] int sowId, [FromForm] ClientSowUpdateForm form, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientSowUpdateAsync | Request received. SowId: {SowId}, ClientId: {ClientId}", sowId, form.ClientId);

            

            var files = form.File is null ? [] : ToFiles([form.File]);
            try
            {
                var result = await clientService.ClientSowUpsertAsync(form, files, sowId ,ActorUserId, ActorUsername, cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }

        [HttpGet("sows/{sowId:int}")]
        public async Task<IActionResult> GetClientSowByIdAsync([FromRoute, Range(1, int.MaxValue)] int sowId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientSowByIdAsync | Request received. SowId: {SowId}", sowId);

            var result = await clientService.GetClientSowByIdAsync(sowId, cancellationToken);

            return result.ToActionResult();
        }

       [HttpGet("{clientId:int}/sows")]
        public async Task<IActionResult> GetClientSowByClientIdAsync( [FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery, Range(1, int.MaxValue)] int? processId = null, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientSowByClientIdAsync | Request received. ClientId: {ClientId}, ProcessId: {ProcessId}, IncludeInactive: {IncludeInactive}", clientId, processId, includeInactive);

            var result = await clientService.GetClientSowByClientIdAsync(clientId, processId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("sows/{sowId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSowDeleteAsync([FromRoute, Range(1, int.MaxValue)] int sowId,[FromQuery, Range(1, int.MaxValue)] int clientId, [FromQuery, Range(1, int.MaxValue)] int userId, [FromQuery, Required, StringLength(500)] string userName, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientSowDeleteAsync | Request received. SowId: {SowId}, ClientId: {ClientId}", sowId, clientId);

            var result = await clientService.ClientSowDeleteAsync(sowId, clientId, userId, userName, cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost("msas")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientMsaUpsertAsync([FromForm] ClientMsaCreateForm form, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientMsaUpsertAsync | Request received. ClientId: {ClientId}, Files: {FileCount}", form.ClientId, form.Files.Count);

         

            var files = ToFiles(form.Files);
            try
            {
                var result = await clientService.ClientMsaUpsertAsync(form, files, 0, ActorUserId,ActorUsername, cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }

        [HttpPut("msas/{msaId:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientMsaUpdateAsync([FromRoute, Range(1, int.MaxValue)] int msaId, [FromForm] ClientMsaUpdateForm form, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientMsaUpdateAsync | Request received. MsaId: {MsaId}, ClientId: {ClientId}", msaId, form.ClientId);

          

            var files = form.File is null ? [] : ToFiles([form.File]);
            try
            {
                var result = await clientService.ClientMsaUpsertAsync(form, files, msaId , ActorUserId, ActorUsername,  cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }

        [HttpGet("msas/{msaId:int}")]
        public async Task<IActionResult> GetClientMsaByIdAsync([FromRoute, Range(1, int.MaxValue)] int msaId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientMsaByIdAsync | Request received. MsaId: {MsaId}", msaId);

            var result = await clientService.GetClientMsaByIdAsync(msaId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{clientId:int}/msas")]
        public async Task<IActionResult> GetClientMsaByClientIdAsync( [FromRoute, Range(1, int.MaxValue)] int clientId,[FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientMsaByClientIdAsync | Request received. ClientId: {ClientId}, IncludeInactive: {IncludeInactive}", clientId, includeInactive);

            var result = await clientService.GetClientMsaByClientIdAsync(clientId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("msas/{msaId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientMsaDeleteAsync([FromRoute, Range(1, int.MaxValue)] int msaId,[FromQuery, Range(1, int.MaxValue)] int clientId,[FromQuery, Range(1, int.MaxValue)] int userId,[FromQuery, Required, StringLength(500)] string userName, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientMsaDeleteAsync | Request received. MsaId: {MsaId}, ClientId: {ClientId}", msaId, clientId);

            var result = await clientService.ClientMsaDeleteAsync(msaId, clientId, userId, userName, cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost("otherdocs")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientOtherDocUpsertAsync([FromForm] ClientOtherDocCreateForm form, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientOtherDocUpsertAsync | Request received. ClientId: {ClientId}, Files: {FileCount}", form.ClientId, form.Files.Count);


            var files = ToFiles(form.Files);
            try
            {
                var result = await clientService.ClientOtherDocUpsertAsync(form, files, 0 , ActorUserId, ActorUsername, cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }

        [HttpPut("otherdocs/{odsId:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientOtherDocUpdateAsync([FromRoute, Range(1, int.MaxValue)] int odsId, [FromForm] ClientOtherDocUpdateForm form, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientOtherDocUpdateAsync | Request received. OdsId: {OdsId}, ClientId: {ClientId}", odsId, form.ClientId);

          

            var files = form.File is null ? [] : ToFiles([form.File]);
            try
            {
                var result = await clientService.ClientOtherDocUpsertAsync(form, files, odsId, ActorUserId, ActorUsername, cancellationToken);
                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files) await file.Content.DisposeAsync();
            }
        }

        [HttpGet("otherdocs/{odsId:int}")]
        public async Task<IActionResult> GetClientOtherDocByIdAsync([FromRoute, Range(1, int.MaxValue)] int odsId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientOtherDocByIdAsync | Request received. OdsId: {OdsId}", odsId);

            var result = await clientService.GetClientOtherDocByIdAsync(odsId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{clientId:int}/otherdocs")]
        public async Task<IActionResult> GetClientOtherDocByClientIdAsync( [FromRoute, Range(1, int.MaxValue)] int clientId, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetClientOtherDocByClientIdAsync | Request received. ClientId: {ClientId}, IncludeInactive: {IncludeInactive}", clientId, includeInactive);

            var result = await clientService.GetClientOtherDocByClientIdAsync(clientId, includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("otherdocs/{odsId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientOtherDocDeleteAsync( [FromRoute, Range(1, int.MaxValue)] int odsId, [FromQuery, Range(1, int.MaxValue)] int clientId,CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | ClientOtherDocDeleteAsync | Request received. OdsId: {OdsId}, ClientId: {ClientId}", odsId, clientId);

            var result = await clientService.ClientOtherDocDeleteAsync(odsId, clientId, ActorUserId, ActorUsername, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("sows/{sowId:int}/file")]
        public async Task<IActionResult> GetClientSowFileAsync([FromRoute, Range(1, int.MaxValue)] int sowId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientSowFileAsync | Request received. SowId: {SowId}", sowId);

            return InlinePdf(await clientService.GetClientSowFileAsync(sowId, cancellationToken));
        }

        [HttpGet("msas/{msaId:int}/file")]
        public async Task<IActionResult> GetClientMsaFileAsync([FromRoute, Range(1, int.MaxValue)] int msaId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientMsaFileAsync | Request received. MsaId: {MsaId}", msaId);

            return InlinePdf(await clientService.GetClientMsaFileAsync(msaId, cancellationToken));
        }

        [HttpGet("otherdocs/{odsId:int}/file")]
        public async Task<IActionResult> GetClientOtherDocFileAsync([FromRoute, Range(1, int.MaxValue)] int odsId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetClientOtherDocFileAsync | Request received. OdsId: {OdsId}", odsId);

            return InlinePdf(await clientService.GetClientOtherDocFileAsync(odsId, cancellationToken));
        }


        [HttpPost("sops")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSopUpsertAsync(
    [FromForm] ClientSopCreateForm form,
    CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | ClientSopUpsertAsync | Request received. ClientId: {ClientId}, Files: {FileCount}",
                form.ClientId, form.Files.Count);

            var files = ToFiles(form.Files);

            try
            {
                var result = await clientService.ClientSopUpsertAsync(
                    form,
                    files,
                    0,
                    ActorUserId,
                    ActorUsername,
                    cancellationToken);

                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files)
                    await file.Content.DisposeAsync();
            }
        }

        [HttpPut("sops/{sopId:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(104_857_600)]
        [RequestFormLimits(MultipartBodyLengthLimit = 104_857_600)]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSopUpdateAsync(
    [FromRoute, Range(1, int.MaxValue)] int sopId,
    [FromForm] ClientSopUpdateForm form,
    CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | ClientSopUpdateAsync | Request received. SopId: {SopId}, ClientId: {ClientId}",
                sopId, form.ClientId);

            var files = form.File is null
                ? []
                : ToFiles([form.File]);

            try
            {
                var result = await clientService.ClientSopUpsertAsync(
                    form,
                    files,
                    sopId,
                    ActorUserId,
                    ActorUsername,
                    cancellationToken);

                return result.ToActionResult();
            }
            finally
            {
                foreach (var file in files)
                    await file.Content.DisposeAsync();
            }
        }

        [HttpGet("sops/{sopId:int}")]
        public async Task<IActionResult> GetClientSopByIdAsync(
    [FromRoute, Range(1, int.MaxValue)] int sopId,
    CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientSopByIdAsync | Request received. SopId: {SopId}",
                sopId);

            var result = await clientService.GetClientSopByIdAsync(
                sopId,
                cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("{clientId:int}/sops")]
        public async Task<IActionResult> GetClientSopByClientIdAsync(
    [FromRoute, Range(1, int.MaxValue)] int clientId,
    [FromQuery] bool includeInactive = false,
    CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetClientSopByClientIdAsync | Request received. ClientId: {ClientId}, IncludeInactive: {IncludeInactive}",
                clientId, includeInactive);

            var result = await clientService.GetClientSopByClientIdAsync(
                clientId,
                includeInactive,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("sops/{sopId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> ClientSopDeleteAsync(
    [FromRoute, Range(1, int.MaxValue)] int sopId,
    [FromQuery, Range(1, int.MaxValue)] int clientId,
    CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | ClientSopDeleteAsync | Request received. SopId: {SopId}, ClientId: {ClientId}",
                sopId, clientId);

            var result = await clientService.ClientSopDeleteAsync(
                sopId,
                clientId,
                ActorUserId,
                ActorUsername,
                cancellationToken);

            return result.ToActionResult();
        }


        [HttpGet("sops/{sopId:int}/file")]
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
            Response.Headers.ContentSecurityPolicy = "frame-ancestors 'self' https://your-frontend-origin";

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
