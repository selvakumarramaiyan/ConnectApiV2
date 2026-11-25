namespace Connect.Application.DTOs.Responses.LearnHub.SoftSkills
{
    public class SoftSkillsSubprocessResponseDto
    {
        public int VId { get; set; }
        public string Training { get; set; } = string.Empty;
        public int? ProcessTraining { get; set; }
        public int? ParentId { get; set; }
        public string? Path { get; set; }
        public string? VideoId { get; set; }
        public int? VFlag { get; set; }
        public int? OrderId { get; set; }
        public int? Active { get; set; }
    }
}
