using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub.SoftSkills
{
    public class SoftSkillsModuleRequestDto
    {
        public int VId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a valid process.")]
        public int ProcessId { get; set; }

        [Required(ErrorMessage = "Module name is required.")]
        [StringLength(200)]
        public string Training { get; set; } = string.Empty;
    }
}
