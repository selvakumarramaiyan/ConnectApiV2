using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub.SoftSkills
{
    public class SaveSoftSkillsArchiveRequestDto
    {
        // 0 = Add, greater than 0 = Update
        [Range(0, int.MaxValue)]
        public int DownId { get; set; }

        [Required(ErrorMessage = "Training Name is required.")]
        [StringLength(500)]
        public string MeetingName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject Name is required.")]
        [StringLength(500)]
        public string SubjectName { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Order number must be non-negative.")]
        public int? OrderNo { get; set; }

        public string? Notes { get; set; }

        [Range(0, 1, ErrorMessage = "Active must be 0 or 1.")]
        public int Active { get; set; } = 1;
    }
}
