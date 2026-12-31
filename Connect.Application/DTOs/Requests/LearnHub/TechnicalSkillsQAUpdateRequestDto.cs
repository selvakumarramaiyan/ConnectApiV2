using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub;

public sealed class TechnicalSkillsQAUpdateRequestDto : IValidatableObject
{
    [Required(ErrorMessage = "Question is mandatory.")]
    public string Question { get; set; } = string.Empty;

    [Required(ErrorMessage = "Question type is mandatory.")]
    [Range(1, 3, ErrorMessage = "Invalid question type.")]
    public int? TypeId { get; set; }

    [Required(ErrorMessage = "Option 1 is mandatory.")]
    [StringLength(500, ErrorMessage = "Option 1 cannot exceed 500 characters.")]
    public string Option1 { get; set; } = string.Empty;

    [Required(ErrorMessage = "Option 2 is mandatory.")]
    [StringLength(500, ErrorMessage = "Option 2 cannot exceed 500 characters.")]
    public string Option2 { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Option 3 cannot exceed 500 characters.")]
    public string? Option3 { get; set; }

    [StringLength(500, ErrorMessage = "Option 4 cannot exceed 500 characters.")]
    public string? Option4 { get; set; }

    [Required(ErrorMessage = "No option chosen.")]
    [Range(1, 4, ErrorMessage = "Choose a valid answer option.")]
    public int? CorrectOption { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        // Validate the selected answer option.
        if (CorrectOption == 3 && string.IsNullOrWhiteSpace(Option3))
        {
            yield return new ValidationResult(
                "The selected answer option is empty.",
                new[] { nameof(Option3) });
        }

        if (CorrectOption == 4 && string.IsNullOrWhiteSpace(Option4))
        {
            yield return new ValidationResult(
                "The selected answer option is empty.",
                new[] { nameof(Option4) });
        }

        // Validate True/False and Yes/No questions.
        if (TypeId == 1)
        {
            var option1 = Option1?.Trim();
            var option2 = Option2?.Trim();

            var isTrueFalse =
                string.Equals(option1, "True", StringComparison.OrdinalIgnoreCase)
                && string.Equals(option2, "False", StringComparison.OrdinalIgnoreCase);

            var isYesNo =
                string.Equals(option1, "Yes", StringComparison.OrdinalIgnoreCase)
                && string.Equals(option2, "No", StringComparison.OrdinalIgnoreCase);

            var isLegacyOption = option1 == "1" && option2 == "0";

            if (!isTrueFalse && !isYesNo && !isLegacyOption)
            {
                yield return new ValidationResult(
                    "Invalid Yes/No or True/False question.",
                    new[] { nameof(Option1), nameof(Option2) });
            }

            if (!string.IsNullOrWhiteSpace(Option3)
                || !string.IsNullOrWhiteSpace(Option4))
            {
                yield return new ValidationResult(
                    "Yes/No and True/False questions allow only two options.",
                    new[] { nameof(Option3), nameof(Option4) });
            }

            if (CorrectOption is 3 or 4)
            {
                yield return new ValidationResult(
                    "Select either Option 1 or Option 2.",
                    new[] { nameof(CorrectOption) });
            }
        }
    }
}