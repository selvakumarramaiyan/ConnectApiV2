namespace Connect.Application.DTOs.Responses.LearnHub.SoftSkills
{
    public class SoftSkillsArchiveResponseDto
    {
        public int DownId { get; set; }
        public string MeetingName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public int? OrderNo { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public int Active { get; set; }
        public bool HasFile { get; set; }
    }
}
