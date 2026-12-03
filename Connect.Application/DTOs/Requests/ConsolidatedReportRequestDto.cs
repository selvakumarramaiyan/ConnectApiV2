using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public sealed class ConsolidatedReportRequestDto : IValidatableObject
    {
        [Required(ErrorMessage = "From Date is required.")]
        public DateTime? FromDate { get; set; }

        [Required(ErrorMessage = "To Date is required.")]
        public DateTime? ToDate { get; set; }

        [Required(ErrorMessage = "Please select at least one Client.")]
        [MinLength(1, ErrorMessage = "Please select at least one Client.")]
        public List<int> ClientIds { get; set; } = [];

        [Required(ErrorMessage = "Please select at least one Process.")]
        [MinLength(1, ErrorMessage = "Please select at least one Process.")]
        public List<int> ProcessIds { get; set; } = [];

        public List<int>? SubProcessIds { get; set; }
        public List<int>? ProcessorIds { get; set; }
        public List<int>? QcByIds { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FromDate is null || ToDate is null)
                yield break; // [Required] already reports these

            if (ToDate.Value.Date < FromDate.Value.Date)
                yield return new ValidationResult("To Date cannot be earlier than From Date.", [nameof(ToDate)]);

            // Same rule as the old page: up to the end of the 3rd calendar month, counting the From Date's month as the first
            var maxToDate = new DateTime(FromDate.Value.Year, FromDate.Value.Month, 1).AddMonths(3).AddDays(-1);
            if (ToDate.Value.Date > maxToDate)
                yield return new ValidationResult("The date range can only be selected within 3 calendar months.", [nameof(ToDate)]);

            if (ClientIds.Any(x => x < 1))
                yield return new ValidationResult("Client ids must be greater than 0.", [nameof(ClientIds)]);
            if (ProcessIds.Any(x => x < 1))
                yield return new ValidationResult("Process ids must be greater than 0.", [nameof(ProcessIds)]);
            if (SubProcessIds?.Any(x => x < 1) == true)
                yield return new ValidationResult("Sub process ids must be greater than 0.", [nameof(SubProcessIds)]);
            if (ProcessorIds?.Any(x => x < 1) == true)
                yield return new ValidationResult("Processor ids must be greater than 0.", [nameof(ProcessorIds)]);
            if (QcByIds?.Any(x => x < 1) == true)
                yield return new ValidationResult("QC By ids must be greater than 0.", [nameof(QcByIds)]);
        }
    }
}
