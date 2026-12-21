using System.ComponentModel.DataAnnotations;
namespace Connect.Application.DTOs.Requests;

public sealed class AnalyticsByProcessorReportRequestDto : IValidatableObject
{
    [Required] public int? Month { get; set; }
    [Required] public int? Year { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    [Range(1, int.MaxValue)] public int? ProcessorId { get; set; }
    [Range(1, int.MaxValue)] public int? PracticeAreaId { get; set; }
    [Range(1, int.MaxValue)] public int? ReportingManagerId { get; set; }
    [StringLength(50)] public string? Shift { get; set; }
    [StringLength(250)] public string? Search { get; set; }
    public string SortBy { get; set; } = "Name";
    public string SortDirection { get; set; } = "ASC";
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 200)] public int PageSize { get; set; } = 50;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FromDate.HasValue && ToDate.HasValue && FromDate > ToDate)
            yield return new ValidationResult("From Date cannot exceed To Date.", [nameof(FromDate), nameof(ToDate)]);
        if (Month is < 1 or > 12)
            yield return new ValidationResult("Month must be 1 through 12.", [nameof(Month)]);
        if (Year is < 1900 or > 9999)
            yield return new ValidationResult("Invalid year.", [nameof(Year)]);
    }
}
