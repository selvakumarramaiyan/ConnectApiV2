using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Requests
{
    public sealed class CAPALogReportRequestDto : IValidatableObject
    {
        [Required]
        public DateTime? FromDate { get; set; }

        [Required]
        public DateTime? ToDate { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one Client is required.")]
        public List<int> ClientIds { get; set; } = [];

        public List<int>? ProcessorIds { get; set; }

        public List<string>? IssueTypes { get; set; }

        public List<string>? Statuses { get; set; }

        // Populated from JWT claims, never from request JSON.
        [JsonIgnore]
        public int LoggedInUserId { get; set; }

        [JsonIgnore]
        public string RoleId { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (FromDate.HasValue &&
                ToDate.HasValue &&
                FromDate.Value.Date > ToDate.Value.Date)
            {
                yield return new ValidationResult(
                    "To Date cannot be earlier than From Date.",
                    [nameof(ToDate)]);
            }

            if (ClientIds is null || ClientIds.Count == 0)
            {
                yield return new ValidationResult(
                    "At least one Client is required.",
                    [nameof(ClientIds)]);
            }

            if (ClientIds?.Any(x => x <= 0) == true)
            {
                yield return new ValidationResult(
                    "Invalid Client ID.",
                    [nameof(ClientIds)]);
            }

            if (ProcessorIds?.Any(x => x <= 0) == true)
            {
                yield return new ValidationResult(
                    "Invalid Processor ID.",
                    [nameof(ProcessorIds)]);
            }

            if (IssueTypes?.Any(x =>
                !new[] { "Internal", "External" }
                    .Contains(x?.Trim(), StringComparer.OrdinalIgnoreCase)) == true)
            {
                yield return new ValidationResult(
                    "Invalid Issue Type. Allowed values: Internal, External.",
                    [nameof(IssueTypes)]);
            }

            if (Statuses?.Any(x =>
                !new[]
                {
                    "Open",
                    "Waiting for Clarification",
                    "Closed"
                }.Contains(x?.Trim(), StringComparer.OrdinalIgnoreCase)) == true)
            {
                yield return new ValidationResult(
                    "Invalid Status selected.",
                    [nameof(Statuses)]);
            }
        }
    }
}
