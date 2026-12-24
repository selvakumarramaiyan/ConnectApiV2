using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub
{
    public class TechnicalSkillsModuleRequestDto
    {
        [Range(0, int.MaxValue)]
        public int VId { get; set; }
        [Range(1, int.MaxValue)]
        public int ProcessTraining { get; set; }
        [Required]
        [StringLength(100)]
        public string Training { get; set; } = string.Empty;
    }
}
