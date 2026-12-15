using Connect.Application.Common.Converters;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses.LearnHub
{
    public class SoftSkillsDashboardResponseDto
    {
        public int RequiredVideos { get; set; }
        public int CompletedVideos { get; set; }
        public int PendingVideos { get; set; }
        public decimal CompletionPercentage { get; set; }
        public int CertificatesEarned { get; set; }
        public bool CertificateEligible { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? CompletionDate { get; set; }
    }

    public sealed class SoftSkillsDashboardVideoResponseDto
    {
        public int VId { get; set; }
        public string VideoTitle { get; set; } = string.Empty;
        public int OrderId { get; set; }
        public bool IsCompleted { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? CompletedOn { get; set; }
    }
}
