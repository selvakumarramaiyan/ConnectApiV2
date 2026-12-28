namespace Connect.Application.DTOs.Responses.LearnHub
{
    public class TechnicalSkillsModuleResponseDto
    {
        public int VId { get; set; }
        public string Training { get; set; } = string.Empty;
        public int ProcessTraining { get; set; }
        public string ProcessName { get; set; } = string.Empty;
        public int Active { get; set; }
    }
}
