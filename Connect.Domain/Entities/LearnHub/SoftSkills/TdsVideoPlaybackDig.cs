namespace Connect.Domain.Entities.LearnHub.SoftSkills
{
    public class TdsVideoPlaybackDig
    {
        public Guid PlaybackId { get; set; }
        public int UserId { get; set; }
        public int VId { get; set; }
        public double DurationSeconds { get; set; }
        public double LastPosition { get; set; }
        public double MaxValidatedPosition { get; set; }
        public DateTime LastHeartbeatUtc { get; set; }
        public bool IsValid { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedOnUtc { get; set; }
    }
}
