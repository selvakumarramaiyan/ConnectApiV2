namespace Connect.Application.DTOs.Responses.LearnHub.SoftSkills
{
    public class SoftSkillsModuleDeleteResponseDto
    {
        public int VId { get; set; }
        public bool IsDeleted { get; set; }
        // Used internally to identify a missing Module.
        [System.Text.Json.Serialization.JsonIgnore]
        public bool ModuleExists { get; set; }
    }
}
