using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub
{
    public class SaveSoftSkillsArchiveRequestDto
    {
        public int DownId { get; set; }
        public string MeetingName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public int? OrderNo { get; set; }
        public string? Notes { get; set; }
        public int Active { get; set; } = 1;
    }
}
