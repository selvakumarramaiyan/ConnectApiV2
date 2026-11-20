using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub.SoftSkills
{
    public class SoftSkillsSubprocessRequestDto
    {
        public int VId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProcessId { get; set; }

        public int? ModuleId { get; set; }

        [Required]
        [StringLength(200)]
        public string Training { get; set; } = string.Empty;

        public bool IsVideo { get; set; }

        [StringLength(200)]
        public string? VideoId { get; set; }
    }
}
