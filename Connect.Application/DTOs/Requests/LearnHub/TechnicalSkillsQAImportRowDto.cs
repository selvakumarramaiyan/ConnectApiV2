using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Requests.LearnHub;

public sealed class TechnicalSkillsQAImportRowDto : IValidatableObject
{
    // Preserve the original Excel row number for validation messages.
    [JsonIgnore]
    public int? ExcelRowNumber { get; set; }

    [JsonPropertyName("Question")]
    [Required(ErrorMessage = "Question is mandatory.")]
    public string Question { get; set; } = string.Empty;

    [JsonPropertyName("TypeId")]
    [Range(1, 3, ErrorMessage = "Invalid question type.")]
    public int TypeId { get; set; }

    [JsonPropertyName("Option1")]
    [Required(ErrorMessage = "Option 1 is mandatory.")]
    [StringLength(500, ErrorMessage = "Option 1 cannot exceed 500 characters.")]
    public string Option1 { get; set; } = string.Empty;

    [JsonPropertyName("Option2")]
    [Required(ErrorMessage = "Option 2 is mandatory.")]
    [StringLength(500, ErrorMessage = "Option 2 cannot exceed 500 characters.")]
    public string Option2 { get; set; } = string.Empty;

    [JsonPropertyName("Option3")]
    [StringLength(500, ErrorMessage = "Option 3 cannot exceed 500 characters.")]
    public string? Option3 { get; set; }

    [JsonPropertyName("Option4")]
    [StringLength(500, ErrorMessage = "Option 4 cannot exceed 500 characters.")]
    public string? Option4 { get; set; }

    [JsonPropertyName("Ans1")]
    [Range(0, 1, ErrorMessage = "Ans 1 must be either 0 or 1.")]
    public int Ans1 { get; set; }

    [JsonPropertyName("Ans2")]
    [Range(0, 1, ErrorMessage = "Ans 2 must be either 0 or 1.")]
    public int Ans2 { get; set; }

    [JsonPropertyName("Ans3")]
    [Range(0, 1, ErrorMessage = "Ans 3 must be either 0 or 1.")]
    public int Ans3 { get; set; }

    [JsonPropertyName("Ans4")]
    [Range(0, 1, ErrorMessage = "Ans 4 must be either 0 or 1.")]
    public int Ans4 { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        // Ensure exactly one answer is selected.
        var selectedCount = Ans1 + Ans2 + Ans3 + Ans4;

        if (selectedCount == 0)
        {
            yield return new ValidationResult(
                "No option chosen.",
                new[] { nameof(Ans1), nameof(Ans2), nameof(Ans3), nameof(Ans4) });

            yield break;
        }

        if (selectedCount > 1)
        {
            yield return new ValidationResult(
                "Only one option can be selected.",
                new[] { nameof(Ans1), nameof(Ans2), nameof(Ans3), nameof(Ans4) });

            yield break;
        }

        // Reuse the individual question validation rules.
        var question = new TechnicalSkillsQAUpdateRequestDto
        {
            Question = Question,
            TypeId = TypeId,
            Option1 = Option1,
            Option2 = Option2,
            Option3 = Option3,
            Option4 = Option4,
            CorrectOption = Ans1 == 1 ? 1 :
                            Ans2 == 1 ? 2 :
                            Ans3 == 1 ? 3 : 4
        };

        foreach (var result in question.Validate(new ValidationContext(question)))
        {
            yield return result;
        }
    }
}