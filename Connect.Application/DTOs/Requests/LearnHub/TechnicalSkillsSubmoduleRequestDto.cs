using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub;

public sealed class TechnicalSkillsSubmoduleRequestDto
{
    [Range(0, int.MaxValue)]
    public int VId { get; set; }

    [Required]
    [StringLength(100)]
    public string Training { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ProcessId { get; set; }

    [Range(1, int.MaxValue)]
    public int ModuleVId { get; set; }
}