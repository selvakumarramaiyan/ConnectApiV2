namespace Connect.Application.DTOs.Responses.LearnHub.SoftSkills
{
    public class SoftSkillsProcessDeleteResultDto
    {
        public int VId { get; set; }
        public bool IsDeleted { get; set; }
        // Internal status used to distinguish
        // an inactive Process from a missing Process.
        public bool ProcessExists { get; set; }
    }
}
