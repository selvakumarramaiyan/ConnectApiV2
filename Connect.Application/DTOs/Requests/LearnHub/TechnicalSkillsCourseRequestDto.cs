using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub;

public sealed class TechnicalSkillsCourseRequestDto
{
    [Required]
    [StringLength(100)]
    public string Training { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ProcessId { get; set; }

    [Range(1, int.MaxValue)]
    public int? ModuleVId { get; set; }

    [Range(1, int.MaxValue)]
    public int? SubmoduleVId { get; set; }

    [Required]
    [StringLength(100)]
    public string VideoId { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsFirstVideo { get; set; }
}