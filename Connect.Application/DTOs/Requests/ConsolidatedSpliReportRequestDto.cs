using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public sealed class ConsolidatedSpliReportRequestDto : IValidatableObject
    {
        [Required(ErrorMessage = "From Date is required.")]
        public DateTime? FromDate { get; set; }

        [Required(ErrorMessage = "To Date is required.")]
        public DateTime? ToDate { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (FromDate.HasValue && ToDate.HasValue)
            {
                if (FromDate.Value.Date > ToDate.Value.Date)
                {
                    yield return new ValidationResult(
                        "From Date cannot be greater than To Date.",
                        new[] { nameof(FromDate), nameof(ToDate) });
                }
            }
        }
    }
}
