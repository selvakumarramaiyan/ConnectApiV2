using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses.LearnHub.SoftSkills
{
    public class SoftSkillsSubprocessDeleteResponseDto
    {
        public int VId { get; set; }
        public bool IsDeleted { get; set; }
        // Used only for service-level result handling.
        [JsonIgnore]
        public bool SubprocessExists { get; set; }
    }
}
