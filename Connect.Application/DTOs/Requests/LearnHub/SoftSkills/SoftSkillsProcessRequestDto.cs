using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub.SoftSkills
{
    public class SoftSkillsProcessRequestDto
    {
        public int VId { get; set; }

        [Required(ErrorMessage = "Process name is required.")]
        [StringLength(200)]
        public string Training { get; set; } = string.Empty;
    }
}
