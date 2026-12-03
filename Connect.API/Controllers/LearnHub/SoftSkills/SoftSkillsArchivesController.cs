using Connect.API.Extensions;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers.LearnHub.SoftSkills
{
    [Route("api/SoftSkills/archives")]
    [ApiController]
    [Authorize(Roles = "500,502")]
    public class SoftSkillsArchivesController(ISoftSkillsArchiveService archiveService,
        ILogger<SoftSkillsArchivesController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

        [HttpGet]
        public async Task<IActionResult> GetArchives(CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetArchives | Request received. ActorUserId: {ActorUserId}", ActorUserId);

            var result = await archiveService.GetArchivesAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetArchives | Request processed. ActorUserId: {ActorUserId}", ActorUserId);

            return result.ToActionResult();
        }

        [HttpGet("{downId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> GetArchiveById(int downId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetArchiveById | ActorUserId: {ActorUserId}, DownId: {DownId}",
                ActorUserId, downId);

            var result = await archiveService.GetByIdAsync(downId, cancellationToken);

            logger.LogInformation("STEP:[2] | GetArchiveById | Completed. DownId: {DownId}", downId);

            return result.ToActionResult();
        }

        [HttpPost]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> SaveArchive([FromBody] SaveSoftSkillsArchiveRequestDto request, CancellationToken cancellationToken)
        {
            var actorUserId = ActorUserId;

            if (actorUserId <= 0)
            {
                return Unauthorized();
            }

            logger.LogInformation("STEP:[1] | SaveArchive | ActorUserId: {ActorUserId}, DownId: {DownId}, OrderNo: {OrderNo}",
                actorUserId, request.DownId, request.OrderNo);

            var actorUserName = User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;

            var result = await archiveService.SaveArchiveAsync(request, actorUserName, cancellationToken);

            logger.LogInformation("STEP:[2] | SaveArchive | Completed. ActorUserId: {ActorUserId}", actorUserId);

            return result.ToActionResult();
        }

        [HttpDelete("{downId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> DeleteArchive(int downId, CancellationToken cancellationToken)
        {
            var actorUserId = ActorUserId;

            if (actorUserId <= 0)
            {
                return Unauthorized();
            }

            logger.LogInformation("STEP:[1] | DeleteArchive | ActorUserId: {ActorUserId}, DownId: {DownId}", actorUserId, downId);

            if (downId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "A valid Archive ID is required."
                });
            }

            var result = await archiveService.DeleteArchiveAsync(downId, cancellationToken);

            logger.LogInformation("STEP:[2] | DeleteArchive | Completed. ActorUserId: {ActorUserId}, DownId: {DownId}",
                actorUserId, downId);

            return result.ToActionResult();
        }

        [HttpPut("{downId:int}/file")]
        [Authorize(Roles = "500")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(22 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 22 * 1024 * 1024)]
        public async Task<IActionResult> UploadArchiveFile(int downId, [FromForm] IFormFile file, CancellationToken cancellationToken)
        {
            var actorUserId = ActorUserId;

            logger.LogInformation(
                "STEP:[1] | UploadArchiveFile | ActorUserId: {ActorUserId}, DownId: {DownId}, FileSize: {FileSize}",
                actorUserId, downId, file?.Length);

            if (actorUserId <= 0)
                return Unauthorized();

            if (downId <= 0)
                return BadRequest(new { message = "Invalid archive ID." });

            if (file is null || file.Length == 0)
                return BadRequest(new { message = "Please select a PDF file." });

            if (file.Length > 20L * 1024 * 1024)
                return BadRequest(new { message = "PDF size cannot exceed 20 MB." });

            await using var stream = file.OpenReadStream();

            var uploadRequest = new SoftSkillsArchiveUploadRequest(stream, file.FileName, file.Length);

            var result = await archiveService.UploadArchiveFileAsync(downId, uploadRequest, cancellationToken);

            logger.LogInformation("STEP:[2] | UploadArchiveFile | Completed. ActorUserId: {ActorUserId}, DownId: {DownId}", actorUserId, downId);

            return result.ToActionResult();
        }

        [HttpGet("{downId:int}/file")]
        public async Task<IActionResult> GetArchiveFile(int downId, [FromQuery] bool download = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetArchiveFile | ActorUserId: {ActorUserId}, DownId: {DownId}, Download: {Download}",
                ActorUserId, downId, download);

            if (downId <= 0)
                return BadRequest(new { message = "Invalid archive ID." });

            var result = await archiveService.GetArchiveFileAsync(downId, cancellationToken);

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Headers["Cache-Control"] = "private, no-store";

            logger.LogInformation("STEP:[2] | GetArchiveFile | PDF ready. DownId: {DownId}, Download: {Download}", downId, download);

            if (download)
            {
                return File(result.Content, "application/pdf", result.FileName, enableRangeProcessing: true);
            }

            Response.Headers["Content-Disposition"] = "inline";

            return File(result.Content, "application/pdf", enableRangeProcessing: true);
        }
    }
}
