using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public sealed class UtilizationReportRequestDto : IValidatableObject
    {
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public List<int>? ProcessorIds { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (!FromDate.HasValue)
            {
                yield return new ValidationResult(
                    "FromDate is required.",
                    [nameof(FromDate)]);
            }

            if (!ToDate.HasValue)
            {
                yield return new ValidationResult(
                    "ToDate is required.",
                    [nameof(ToDate)]);
            }

            if (FromDate.HasValue && ToDate.HasValue &&
                FromDate.Value.Date > ToDate.Value.Date)
            {
                yield return new ValidationResult(
                    "FromDate cannot be greater than ToDate.",
                    [nameof(FromDate), nameof(ToDate)]);
            }

            if (ProcessorIds?.Any(id => id <= 0) == true)
            {
                yield return new ValidationResult(
                    "ProcessorIds must contain valid positive IDs.",
                    [nameof(ProcessorIds)]);
            }
        }
    }
}
