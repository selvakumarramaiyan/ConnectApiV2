using Connect.API.Extensions;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers.LearnHub
{
    [ApiController]
    [Route("api/SoftSkills/archives")]
    public class SoftSkillsArchivesController(ISoftSkillsArchiveService archiveService,
        ILogger<SoftSkillsArchivesController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

        [HttpGet]
        public async Task<IActionResult> GetGridAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortBy = "DownId", [FromQuery] string? sortDirection = "DESC",
            [FromQuery] bool? active = true, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetGridAsync | ActorUserId: {ActorUserId}, Page: {Page}, PageSize: {PageSize}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                ActorUserId, page, pageSize, sortBy, sortDirection);

            var result = await archiveService.GetGridAsync(page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{downId:int}")]
        public async Task<IActionResult> GetArchiveById(int downId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetArchiveById | ActorUserId: {ActorUserId}, DownId: {DownId}", ActorUserId, downId);
            var result = await archiveService.GetByIdAsync(downId, cancellationToken);
            logger.LogInformation("STEP:[2] | GetArchiveById | Completed. Success: {Success}", result.Success);
            return result.ToActionResult();
        }

        [HttpDelete("{downId:int}")]
        [Authorize(Roles = "500,507")]
        public async Task<IActionResult> DeleteArchive(int downId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | DeleteArchive | ActorUserId: {ActorUserId}, DownId: {DownId}", ActorUserId, downId);
            var result = await archiveService.DeleteArchiveAsync(downId, cancellationToken);
            logger.LogInformation("STEP:[2] | DeleteArchive | Completed. Success: {Success}", result.Success);
            return result.ToActionResult();
        }

        [HttpPost]
        [Authorize(Roles = "500,507")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(22 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 22 * 1024 * 1024)]
        public async Task<IActionResult> SaveArchive([FromForm] SaveSoftSkillsArchiveForm form, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | SaveArchive | ActorUserId: {ActorUserId}, DownId: {DownId}, FileSize: {FileSize}",
                ActorUserId, form.DownId, form.File?.Length);
            var actorUserName = User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;
            var request = new SaveSoftSkillsArchiveRequestDto
            {
                DownId = form.DownId,
                MeetingName = form.MeetingName,
                SubjectName = form.SubjectName,
                OrderNo = form.OrderNo,
                Notes = form.Notes,
                Active = form.Active
            };
            if (form.File is null)
            {
                var result = await archiveService.SaveArchiveAsync(request, actorUserName, null, cancellationToken);
                logger.LogInformation("STEP:[2] | SaveArchive | Completed. Success: {Success}", result.Success);
                return result.ToActionResult();
            }

            await using var stream = form.File.OpenReadStream();
            var upload = new SoftSkillsArchiveUploadRequest(stream, form.File.FileName, form.File.Length);
            var saved = await archiveService.SaveArchiveAsync(request, actorUserName, upload, cancellationToken);
            logger.LogInformation("STEP:[2] | SaveArchive | Completed. Success: {Success}", saved.Success);
            return saved.ToActionResult();
        }

        [HttpGet("{downId:int}/file")]
        public async Task<IActionResult> GetArchiveFile(int downId, [FromQuery] bool download = false,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetArchiveFile | ActorUserId: {ActorUserId}, DownId: {DownId}, Download: {Download}",
                ActorUserId, downId, download);
            var result = await archiveService.GetArchiveFileResultAsync(downId, cancellationToken);
            if (!result.Success || result.Data is null) return result.ToActionResult();
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Headers["Cache-Control"] = "private, no-store";
            logger.LogInformation("STEP:[2] | GetArchiveFile | PDF ready. DownId: {DownId}", downId);
            if (download) return File(result.Data.Content, "application/pdf", result.Data.FileName, enableRangeProcessing: true);
            Response.Headers["Content-Disposition"] = "inline";
            return File(result.Data.Content, "application/pdf", enableRangeProcessing: true);
        }
    }
}
