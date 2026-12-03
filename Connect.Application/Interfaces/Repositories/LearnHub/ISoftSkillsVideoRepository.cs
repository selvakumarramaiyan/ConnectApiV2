using Connect.Application.DTOs.Requests.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ISoftSkillsVideoRepository
    {
        Task<SoftSkillsVideoDto?> GetVideoAsync(int vId, int trackedProcessId, CancellationToken cancellationToken = default);

        Task<Guid> StartPlaybackAsync(int userId, int vId, double duration, CancellationToken cancellationToken = default);

        Task<PlaybackValidationResponseDto?> UpdatePlaybackAsync(int userId, PlaybackHeartbeatRequestDto request,
            CancellationToken cancellationToken = default);

        Task<PlaybackCompletionResultDto?> CompletePlaybackAsync(int userId, int trackedProcessId, PlaybackTokenRequestDto request,
            CancellationToken cancellationToken = default);

        Task<bool> InvalidatePlaybackAsync(int userId, PlaybackTokenRequestDto request,
            CancellationToken cancellationToken = default);

        Task<VideoCertificateProgressDto> GetCertificateProgressAsync(int userId, int trackedProcessId,
            CancellationToken cancellationToken = default);
    }
}
