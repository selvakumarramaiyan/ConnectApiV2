using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub
{
    public class TechnicalSkillsProcessRequestDto
    {
        [Range(0, int.MaxValue)]
        public int VId { get; set; }
        [Required]
        [StringLength(100)]
        public string Training { get; set; } = string.Empty;
    }
}
