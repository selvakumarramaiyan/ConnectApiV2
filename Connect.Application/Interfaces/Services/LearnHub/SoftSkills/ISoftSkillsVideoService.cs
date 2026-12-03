using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills.Video;

namespace Connect.Application.Interfaces.Services.LearnHub.SoftSkills
{
    public interface ISoftSkillsVideoService
    {
        Task<ServiceResultInfo<SoftSkillsVideoDto>> GetVideoAsync(int vId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<PlaybackTokenResponseDto>> StartAsync(int userId, StartPlaybackRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<PlaybackValidationResponseDto>> HeartbeatAsync(int userId, PlaybackHeartbeatRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<VideoCertificateProgressDto>> CompleteAsync(int userId, PlaybackTokenRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<PlaybackValidationResponseDto>> ViolationAsync(int userId, PlaybackTokenRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<VideoCertificateProgressDto>> ProgressAsync(int userId,
            CancellationToken cancellationToken = default);
    }
}
