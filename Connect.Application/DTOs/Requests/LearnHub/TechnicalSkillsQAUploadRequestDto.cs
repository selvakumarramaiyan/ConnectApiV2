using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub;

public sealed class TechnicalSkillsQAUploadRequestDto : IValidatableObject
{
    [Required(ErrorMessage = "Please select an Excel file.")]
    public IFormFile? File { get; set; }

    public bool ReplaceExisting { get; set; } = false;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (File is null)
            yield break;

        // Validate empty file.
        if (File.Length == 0)
        {
            yield return new ValidationResult(
                "The uploaded Excel file is empty.",
                new[] { nameof(File) });

            yield break;
        }

        // Allow only supported Excel file extensions.
        var extension = Path.GetExtension(File.FileName);

        if (!string.Equals(extension, ".xls", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(extension, ".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "Invalid file format. Please upload only Excel Files files.",
                new[] { nameof(File) });
        }
    }
}