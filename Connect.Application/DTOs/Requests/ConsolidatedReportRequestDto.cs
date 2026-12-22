
using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests;

public sealed class ConsolidatedReportRequestDto : IValidatableObject
{
    [Required(ErrorMessage = "From Date is required.")]
    public DateTime? FromDate { get; set; }

    [Required(ErrorMessage = "To Date is required.")]
    public DateTime? ToDate { get; set; }

    public List<int>? ClientIds { get; set; } = [];
  
    public List<int>? ProcessIds { get; set; } = [];

    public List<int>? SubProcessIds { get; set; }

    public List<int>? ProcessorIds { get; set; }

    public List<int>? QcByIds { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        // Date validation
        if (FromDate.HasValue && ToDate.HasValue)
        {
            var fromDate = FromDate.Value.Date;
            var toDate = ToDate.Value.Date;

            // To Date must not be earlier than From Date
            if (toDate < fromDate)
            {
                yield return new ValidationResult(
                    "To Date cannot be earlier than From Date.",
                    [nameof(ToDate)]);
            }

            // Maximum three calendar months
            var maxToDate = new DateTime(
                fromDate.Year,
                fromDate.Month,
                1)
                .AddMonths(3)
                .AddDays(-1);

            if (toDate > maxToDate)
            {
                yield return new ValidationResult(
                    "The date range can only be selected within 3 calendar months.",
                    [nameof(ToDate)]);
            }
        }

        // Required Client IDs must be greater than zero
        if (ClientIds is not null && ClientIds.Any(x => x <= 0))
        {
            yield return new ValidationResult(
                "Client ids must be greater than 0.",
                [nameof(ClientIds)]);
        }

        // Required Process IDs must be greater than zero
        if (ProcessIds is not null && ProcessIds.Any(x => x <= 0))
        {
            yield return new ValidationResult(
                "Process ids must be greater than 0.",
                [nameof(ProcessIds)]);
        }

        // Optional SubProcess IDs
        if (SubProcessIds?.Any(x => x <= 0) == true)
        {
            yield return new ValidationResult(
                "Sub process ids must be greater than 0.",
                [nameof(SubProcessIds)]);
        }

        // Optional Processor IDs
        if (ProcessorIds?.Any(x => x <= 0) == true)
        {
            yield return new ValidationResult(
                "Processor ids must be greater than 0.",
                [nameof(ProcessorIds)]);
        }

        // Optional QC By IDs
        if (QcByIds?.Any(x => x <= 0) == true)
        {
            yield return new ValidationResult(
                "QC By ids must be greater than 0.",
                [nameof(QcByIds)]);
        }
    }
}
