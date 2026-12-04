using Connect.Application.Common.Converters;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses.LearnHub
{
    public class SoftSkillsArchiveResponseDto
    {
        public int DownId { get; set; }
        public string MeetingName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public int? OrderNo { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public int Active { get; set; }
        public bool HasFile { get; set; }
    }
}
