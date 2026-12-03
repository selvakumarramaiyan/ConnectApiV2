using Connect.API.Extensions;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills.Video;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers.LearnHub.SoftSkills
{
    [Route("api/SoftSkills/videos")]
    [ApiController]
    [Authorize(Roles = "500, 502")]
    public class SoftSkillsVideoController : ControllerBase
    {
        private readonly ISoftSkillsVideoService _service;
        private readonly ISoftSkillsCertificateService _certificateService;
        private readonly ILogger<SoftSkillsVideoController> _logger;

        public SoftSkillsVideoController(ISoftSkillsVideoService service, ISoftSkillsCertificateService certificateService,
            ILogger<SoftSkillsVideoController> logger)
        {
            _service = service;
            _certificateService = certificateService;
            _logger = logger;
        }

        // GET VIDEO
        [HttpGet("{vId:int}")]
        public async Task<IActionResult> GetVideo(int vId, CancellationToken cancellationToken)
        {
            const string operationName = nameof(GetVideo);

            _logger.LogInformation("START | {Operation} | VId: {VId}", operationName, vId);

            var result = await _service.GetVideoAsync(vId, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | VId: {VId} | StatusCode: {StatusCode}",
                operationName, vId, (response as ObjectResult)?.StatusCode ?? (response as StatusCodeResult)?.StatusCode ?? 200);

            return response;
        }

        // START VIDEO PLAYBACK
        [HttpPost("playback/start")]
        public async Task<IActionResult> StartPlayback([FromBody] StartPlaybackRequestDto request, CancellationToken cancellationToken)
        {
            const string operationName = nameof(StartPlayback);
            int? CurrentUserId = int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

            if (CurrentUserId is not int userId)
            {
                _logger.LogWarning("UNAUTHORIZED | {Operation} | Invalid UserId claim.", operationName);
                return Unauthorized();
            }

            _logger.LogInformation("START | {Operation} | UserId: {UserId}", operationName, userId);

            var result = await _service.StartAsync(userId, request, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | UserId: {UserId} | StatusCode: {StatusCode}",
                operationName, userId, (response as ObjectResult)?.StatusCode?? (response as StatusCodeResult)?.StatusCode?? 200);

            return response;
        }

        // VIDEO PLAYBACK HEARTBEAT
        [HttpPost("playback/heartbeat")]
        public async Task<IActionResult> UpdatePlayback([FromBody] PlaybackHeartbeatRequestDto request, CancellationToken cancellationToken)
        {
            const string operationName = nameof(UpdatePlayback);
            int? CurrentUserId = int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

            if (CurrentUserId is not int userId)
            {
                _logger.LogWarning("UNAUTHORIZED | {Operation} | Invalid UserId claim.", operationName);
                return Unauthorized();
            }

            _logger.LogInformation("START | {Operation} | UserId: {UserId}", operationName, userId);

            var result = await _service.HeartbeatAsync(userId, request, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | UserId: {UserId} | StatusCode: {StatusCode}",
                operationName, userId, (response as ObjectResult)?.StatusCode?? (response as StatusCodeResult)?.StatusCode?? 200);

            return response;
        }

        // COMPLETE VIDEO PLAYBACK
        [HttpPost("playback/complete")]
        public async Task<IActionResult> CompletePlayback([FromBody] PlaybackTokenRequestDto request, CancellationToken cancellationToken)
        {
            const string operationName = nameof(CompletePlayback);
            int? CurrentUserId = int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

            if (CurrentUserId is not int userId)
            {
                _logger.LogWarning("UNAUTHORIZED | {Operation} | Invalid UserId claim.", operationName);
                return Unauthorized();
            }

            _logger.LogInformation("START | {Operation} | UserId: {UserId}", operationName, userId);

            var result = await _service.CompleteAsync(userId, request, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | UserId: {UserId} | StatusCode: {StatusCode}",
                operationName, userId, (response as ObjectResult)?.StatusCode?? (response as StatusCodeResult)?.StatusCode?? 200);

            return response;
        }

        // REGISTER PLAYBACK VIOLATION
        [HttpPost("playback/violation")]
        public async Task<IActionResult> RegisterViolation([FromBody] PlaybackTokenRequestDto request, CancellationToken cancellationToken)
        {
            const string operationName = nameof(RegisterViolation);
            int? CurrentUserId = int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

            if (CurrentUserId is not int userId)
            {
                _logger.LogWarning("UNAUTHORIZED | {Operation} | Invalid UserId claim.", operationName);
                return Unauthorized();
            }

            _logger.LogInformation("START | {Operation} | UserId: {UserId}", operationName, userId);

            var result = await _service.ViolationAsync(userId, request, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | UserId: {UserId} | StatusCode: {StatusCode}",
                operationName, userId, (response as ObjectResult)?.StatusCode?? (response as StatusCodeResult)?.StatusCode?? 200);

            return response;
        }

        // GET CERTIFICATE PROGRESS
        [HttpGet("certificate/progress")]
        public async Task<IActionResult> GetCertificateProgress(CancellationToken cancellationToken)
        {
            const string operationName = nameof(GetCertificateProgress);
            int? CurrentUserId = int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

            if (CurrentUserId is not int userId)
            {
                _logger.LogWarning("UNAUTHORIZED | {Operation} | Invalid UserId claim.", operationName);
                return Unauthorized();
            }

            _logger.LogInformation("START | {Operation} | UserId: {UserId}", operationName, userId);

            var result = await _service.ProgressAsync(userId, cancellationToken);

            var response = result.ToActionResult();

            _logger.LogInformation("END | {Operation} | UserId: {UserId} | StatusCode: {StatusCode}", operationName, userId,
                (response as ObjectResult)?.StatusCode?? (response as StatusCodeResult)?.StatusCode?? 200);

            return response;
        }

        // DOWNLOAD CERTIFICATE PDF
        [HttpGet("certificate/download")]
        public async Task<IActionResult> DownloadCertificate(CancellationToken cancellationToken)
        {
            const string operationName = nameof(DownloadCertificate);
            int? CurrentUserId = int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

            if (CurrentUserId is not int userId)
            {
                _logger.LogWarning("UNAUTHORIZED | {Operation} | Invalid UserId claim.", operationName);

                return Unauthorized(new
                {
                    message = "Unable to identify the logged-in employee."
                });
            }

            _logger.LogInformation("START | {Operation} | UserId: {UserId}", operationName, userId);

            // Fetch the latest certificate progress from the database.
            var result = await _service.ProgressAsync(userId, cancellationToken);

            if (!result.Success || result.Data is null)
            {
                var response = result.ToActionResult();

                _logger.LogWarning("END | {Operation} | UserId: {UserId} | Progress retrieval failed | StatusCode: {StatusCode}",
                    operationName, userId, (response as ObjectResult)?.StatusCode
                        ?? (response as StatusCodeResult)?.StatusCode?? 500);

                return response;
            }

            var progress = result.Data;

            _logger.LogInformation(
                "Certificate Progress | UserId: {UserId} | CompletedCount: {CompletedCount} | RequiredCount: {RequiredCount} | Eligible: {Eligible}",
                userId,
                progress.CompletedCount,
                progress.RequiredCount,
                progress.CertificateEligible);

            // Validate certificate eligibility.
            if (!progress.CertificateEligible ||
                progress.RequiredCount <= 0 ||
                progress.CompletedCount != progress.RequiredCount)
            {
                _logger.LogWarning(
                    "END | {Operation} | UserId: {UserId} | Certificate not eligible | StatusCode: 409",
                    operationName,
                    userId);

                return Conflict(new
                {
                    message = "Complete all required training videos before downloading your certificate."
                });
            }

            // Validate employee name.
            if (string.IsNullOrWhiteSpace(progress.EmployeeName))
            {
                _logger.LogWarning(
                    "END | {Operation} | UserId: {UserId} | Employee name unavailable | StatusCode: 422",
                    operationName,
                    userId);

                return UnprocessableEntity(new
                {
                    message = "Employee name is unavailable."
                });
            }

            // Validate completion date.
            if (progress.CompletionDate is not DateTime completionDate)
            {
                _logger.LogWarning(
                    "END | {Operation} | UserId: {UserId} | Completion date unavailable | StatusCode: 422",
                    operationName,
                    userId);

                return UnprocessableEntity(new
                {
                    message = "Training completion date is unavailable."
                });
            }

            // Generate PDF using the existing certificate template.
            var pdfBytes = _certificateService.Generate(progress.EmployeeName, completionDate);

            var fileName = $"States_Pronunciation_Certificate_{userId}.pdf";

            // Prevent caching of employee-specific PDF files.
            Response.Headers.CacheControl = "no-store";

            _logger.LogInformation(
                "END | {Operation} | UserId: {UserId} | FileName: {FileName} | FileSize: {FileSize} bytes | StatusCode: 200",
                operationName,
                userId,
                fileName,
                pdfBytes.Length);

            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
