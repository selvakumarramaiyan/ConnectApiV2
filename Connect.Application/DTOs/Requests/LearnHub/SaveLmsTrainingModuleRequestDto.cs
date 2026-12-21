namespace Connect.Application.DTOs.Requests.LearnHub
{
    public class SaveLmsTrainingModuleRequestDto
    {
        public int VId { get; set; }
        public int ProcessTraining { get; set; }
        public string Training { get; set; } = string.Empty;
    }
}
