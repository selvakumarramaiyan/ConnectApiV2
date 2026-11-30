namespace Connect.Application.DTOs.Requests.LearnHub.SoftSkills.Video
{
    // Video details
    public sealed class SoftSkillsVideoDto
    {
        public int VId { get; set; }
        public string Training { get; set; } = string.Empty;
        public string VideoId { get; set; } = string.Empty;
        public bool TrackCompletion { get; set; }
    }

    // Start playback
    public sealed class StartPlaybackRequestDto
    {
        public int VId { get; set; }
        public double Duration { get; set; }
    }

    // Heartbeat
    public sealed class PlaybackHeartbeatRequestDto
    {
        public int VId { get; set; }
        public Guid Token { get; set; }
        public double CurrentTime { get; set; }
    }

    // Complete / invalidate playback
    public sealed class PlaybackTokenRequestDto
    {
        public int VId { get; set; }
        public Guid Token { get; set; }
    }

    // Start response
    public sealed class PlaybackTokenResponseDto
    {
        public Guid Token { get; set; }
    }

    // Heartbeat response
    public sealed class PlaybackValidationResponseDto
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    // Completion SP response
    public sealed class PlaybackCompletionResultDto
    {
        public bool IsCompleted { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    // Certificate progress
    public sealed class VideoCertificateProgressDto
    {
        public int CompletedCount { get; set; }
        public int RequiredCount { get; set; }
        public bool CertificateEligible { get; set; }

        public string? EmployeeName { get; set; }
        public DateTime? CompletionDate { get; set; }
    }
}
