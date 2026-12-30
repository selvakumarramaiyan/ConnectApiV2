using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub;

public sealed class TechnicalSkillsCourseRequestDto : IValidatableObject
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
    public bool IsVideo { get; set; }
    [StringLength(100)]
    public string? VideoId { get; set; }
    public string? Description { get; set; }
    public bool IsFirstVideo { get; set; }
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (!IsVideo)
            yield break;

        if (string.IsNullOrWhiteSpace(VideoId))
            yield return new ValidationResult(
                "Video ID is required.",
                new[] { nameof(VideoId) });

        if (string.IsNullOrWhiteSpace(Description))
            yield return new ValidationResult(
                "Description is required.",
                new[] { nameof(Description) });
    }
}
