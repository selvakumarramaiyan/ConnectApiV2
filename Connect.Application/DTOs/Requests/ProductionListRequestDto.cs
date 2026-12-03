using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public sealed class ProductionListRequestDto : IValidatableObject
    {
        [StringLength(300)]
        public string? Search { get; set; }

        [Range(1, int.MaxValue)]
        public int? ReferenceId { get; set; }

        [Required(ErrorMessage = "Client ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Client ID.")]
        public int? ClientId { get; set; }

        public DateOnly? FromDate { get; set; }

        public DateOnly? ToDate { get; set; }

        [StringLength(250)]
        public string? Process { get; set; }

        [StringLength(250)]
        public string? SubProcess { get; set; }

        [StringLength(100)]
        public string? Status { get; set; }

        [StringLength(50)]
        public string? ProcessedBy { get; set; }

        public DateOnly? QcDate { get; set; }

        [StringLength(50)]
        public string? QcProcessedBy { get; set; }

        [StringLength(300)]
        public string? Bdm { get; set; }

        [Range(1, int.MaxValue)]
        public int? AgencyId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FromDate.HasValue && ToDate.HasValue && FromDate > ToDate)
                yield return new ValidationResult("From Date cannot be greater than To Date.", [nameof(FromDate), nameof(ToDate)]);
        }
    }
}
