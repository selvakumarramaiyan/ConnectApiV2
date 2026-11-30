using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills.Video;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub.SoftSkills
{
    public class SoftSkillsVideoService : ISoftSkillsVideoService
    {
        private readonly ISoftSkillsVideoRepository _repository;
        private readonly ILogger<SoftSkillsVideoService> _logger;
        private readonly int _trackedProcessId;

        public SoftSkillsVideoService(ISoftSkillsVideoRepository repository, IConfiguration configuration,
            ILogger<SoftSkillsVideoService> logger)
        {
            _repository = repository;
            _logger = logger;

            _trackedProcessId = configuration.GetValue<int>("SoftSkillsVideo:TrackedProcessId");

            if (_trackedProcessId <= 0)
            {
                throw new InvalidOperationException("SoftSkillsVideo:TrackedProcessId is not configured.");
            }
        }

        // ==========================================
        // GET VIDEO
        // ==========================================

        public async Task<ServiceResultInfo<SoftSkillsVideoDto>>
            GetVideoAsync(
                int vId,
                CancellationToken cancellationToken = default)
        {
            if (vId <= 0)
            {
                return ServiceResultInfo<SoftSkillsVideoDto>.ErrorResult(
                    "Invalid video ID.",
                    HttpStatusCode.BadRequest);
            }

            var video = await _repository.GetVideoAsync(
                vId,
                _trackedProcessId,
                cancellationToken);

            if (video is null)
            {
                return ServiceResultInfo<SoftSkillsVideoDto>.ErrorResult(
                    "Video not found.",
                    HttpStatusCode.NotFound);
            }

            return ServiceResultInfo<SoftSkillsVideoDto>.SuccessResult(
                "Video details retrieved successfully.",
                video,
                HttpStatusCode.OK);
        }

        // ==========================================
        // START PLAYBACK
        // ==========================================

        public async Task<ServiceResultInfo<PlaybackTokenResponseDto>>
            StartAsync(
                int userId,
                StartPlaybackRequestDto request,
                CancellationToken cancellationToken = default)
        {
            if (userId <= 0 ||
                request.VId <= 0 ||
                !double.IsFinite(request.Duration) ||
                request.Duration < 1 ||
                request.Duration > 36000)
            {
                return ServiceResultInfo<PlaybackTokenResponseDto>.ErrorResult(
                    "Invalid playback request.",
                    HttpStatusCode.BadRequest);
            }

            var video = await _repository.GetVideoAsync(
                request.VId,
                _trackedProcessId,
                cancellationToken);

            if (video is null || !video.TrackCompletion)
            {
                return ServiceResultInfo<PlaybackTokenResponseDto>.ErrorResult(
                    "Tracked video not found.",
                    HttpStatusCode.NotFound);
            }

            var token = await _repository.StartPlaybackAsync(
                userId,
                request.VId,
                request.Duration,
                cancellationToken);

            _logger.LogInformation(
                "Video playback started | UserId: {UserId} | VId: {VId}",
                userId,
                request.VId);

            return ServiceResultInfo<PlaybackTokenResponseDto>.SuccessResult(
                "Video playback started.",
                new PlaybackTokenResponseDto { Token = token },
                HttpStatusCode.OK);
        }

        // ==========================================
        // HEARTBEAT
        // ==========================================

        public async Task<ServiceResultInfo<PlaybackValidationResponseDto>>
            HeartbeatAsync(
                int userId,
                PlaybackHeartbeatRequestDto request,
                CancellationToken cancellationToken = default)
        {
            if (userId <= 0 ||
                request.VId <= 0 ||
                request.Token == Guid.Empty ||
                !double.IsFinite(request.CurrentTime) ||
                request.CurrentTime < 0)
            {
                return ServiceResultInfo<PlaybackValidationResponseDto>
                    .ErrorResult(
                        "Invalid playback heartbeat.",
                        HttpStatusCode.BadRequest);
            }

            var result = await _repository.UpdatePlaybackAsync(
                userId,
                request,
                cancellationToken);

            if (result is null || !result.IsValid)
            {
                return ServiceResultInfo<PlaybackValidationResponseDto>
                    .ErrorResult(
                        result?.Message ?? "Playback validation failed.",
                        HttpStatusCode.Conflict);
            }

            return ServiceResultInfo<PlaybackValidationResponseDto>
                .SuccessResult(
                    "Playback validated.",
                    result,
                    HttpStatusCode.OK);
        }

        // ==========================================
        // COMPLETE VIDEO
        // ==========================================

        public async Task<ServiceResultInfo<VideoCertificateProgressDto>>
            CompleteAsync(
                int userId,
                PlaybackTokenRequestDto request,
                CancellationToken cancellationToken = default)
        {
            if (userId <= 0 ||
                request.VId <= 0 ||
                request.Token == Guid.Empty)
            {
                return ServiceResultInfo<VideoCertificateProgressDto>
                    .ErrorResult(
                        "Invalid completion request.",
                        HttpStatusCode.BadRequest);
            }

            var completion = await _repository.CompletePlaybackAsync(
                userId,
                _trackedProcessId,
                request,
                cancellationToken);

            if (completion is null || !completion.IsCompleted)
            {
                return ServiceResultInfo<VideoCertificateProgressDto>
                    .ErrorResult(
                        completion?.Message ?? "Video completion failed.",
                        HttpStatusCode.Conflict);
            }

            var progress = await _repository.GetCertificateProgressAsync(
                userId,
                _trackedProcessId,
                cancellationToken);

            _logger.LogInformation(
                "Video completed | UserId: {UserId} | VId: {VId}",
                userId,
                request.VId);

            return ServiceResultInfo<VideoCertificateProgressDto>
                .SuccessResult(
                    "Video completion saved successfully.",
                    progress,
                    HttpStatusCode.OK);
        }

        // ==========================================
        // REGISTER VIOLATION
        // ==========================================

        public async Task<ServiceResultInfo<PlaybackValidationResponseDto>>
            ViolationAsync(
                int userId,
                PlaybackTokenRequestDto request,
                CancellationToken cancellationToken = default)
        {
            if (userId <= 0 ||
                request.VId <= 0 ||
                request.Token == Guid.Empty)
            {
                return ServiceResultInfo<PlaybackValidationResponseDto>
                    .ErrorResult(
                        "Invalid playback session.",
                        HttpStatusCode.BadRequest);
            }

            var invalidated = await _repository.InvalidatePlaybackAsync(
                userId,
                request,
                cancellationToken);

            if (!invalidated)
            {
                return ServiceResultInfo<PlaybackValidationResponseDto>
                    .ErrorResult(
                        "Active playback session not found.",
                        HttpStatusCode.NotFound);
            }

            _logger.LogWarning(
                "Playback session invalidated | UserId: {UserId} | VId: {VId}",
                userId,
                request.VId);

            return ServiceResultInfo<PlaybackValidationResponseDto>
                .SuccessResult(
                    "Playback session invalidated.",
                    new PlaybackValidationResponseDto
                    {
                        IsValid = false,
                        Message = "Playback session invalidated."
                    },
                    HttpStatusCode.OK);
        }

        // ==========================================
        // CERTIFICATE PROGRESS
        // ==========================================

        public async Task<ServiceResultInfo<VideoCertificateProgressDto>>
            ProgressAsync(
                int userId,
                CancellationToken cancellationToken = default)
        {
            if (userId <= 0)
            {
                return ServiceResultInfo<VideoCertificateProgressDto>
                    .ErrorResult(
                        "Invalid user.",
                        HttpStatusCode.Unauthorized);
            }

            var result = await _repository.GetCertificateProgressAsync(
                userId,
                _trackedProcessId,
                cancellationToken);

            return ServiceResultInfo<VideoCertificateProgressDto>
                .SuccessResult(
                    "Certificate progress retrieved.",
                    result,
                    HttpStatusCode.OK);
        }
    }
}
