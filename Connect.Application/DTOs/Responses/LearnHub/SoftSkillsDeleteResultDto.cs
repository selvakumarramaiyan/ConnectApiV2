namespace Connect.Application.DTOs.Responses.LearnHub
{
    public class SoftSkillsDeleteResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string DeleteType { get; set; } = string.Empty;
        public int VId { get; set; }
    }
}
