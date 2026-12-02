namespace Connect.Domain.Entities.LearnHub.SoftSkills
{
    public class SoftSkillsArchive
    {
        public int DownID { get; set; }
        public string? MeetingName { get; set; }
        public string? SubjectName { get; set; }
        public string? Filename { get; set; }
        public string? FilePath { get; set; }
        public int? OrderNo { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Notes { get; set; }
        public string? CreatedBy { get; set; }
        public int? Active { get; set; }
    }
}
