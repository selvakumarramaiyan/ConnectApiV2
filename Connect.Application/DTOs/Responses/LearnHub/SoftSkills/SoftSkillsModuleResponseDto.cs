namespace Connect.Application.DTOs.Responses.LearnHub.SoftSkills
{
    public class SoftSkillsModuleResponseDto
    {
        public int VId { get; set; }
        public string Training { get; set; } = string.Empty;
        public int? ProcessTraining { get; set; }
        public int? ParentId { get; set; }
        public int? Active { get; set; }
    }
}
