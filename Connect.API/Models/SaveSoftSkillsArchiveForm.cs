namespace Connect.Application.DTOs.Requests.LearnHub
{
    public class SaveSoftSkillsArchiveForm
    {
        public int DownId { get; set; }
        public string MeetingName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public int? OrderNo { get; set; }
        public string? Notes { get; set; }
        public int Active { get; set; } = 1;
        public IFormFile? File { get; set; }
    }
}
