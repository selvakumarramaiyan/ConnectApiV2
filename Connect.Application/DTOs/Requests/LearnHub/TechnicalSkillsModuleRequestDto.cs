namespace Connect.Application.DTOs.Requests.LearnHub
{
    public class TechnicalSkillsModuleRequestDto
    {
        public int VId { get; set; }
        public int ProcessTraining { get; set; }
        public string Training { get; set; } = string.Empty;
    }
}
