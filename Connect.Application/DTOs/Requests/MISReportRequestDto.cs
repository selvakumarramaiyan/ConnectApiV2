using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{

    public sealed class MISReportRequestDto : IValidatableObject
    {
        public int Action { get; set; }

        public int? Month { get; set; }

        public int? Year { get; set; }

        public List<int>? ClientIds { get; set; }

        public List<int>? ProcessIds { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (Action <= 0)
            {
                yield return new ValidationResult(
                    "Action must be a valid positive value.",
                    [nameof(Action)]);
            }

            if (Action is not (1 or 2))
            {
                yield return new ValidationResult(
                    "Action must be either 1 or 2.",
                    [nameof(Action)]);
            }

            if (Month.HasValue &&
                (Month.Value < 1 || Month.Value > 12))
            {
                yield return new ValidationResult(
                    "Month must be between 1 and 12.",
                    [nameof(Month)]);
            }

            if (Year.HasValue &&
                (Year.Value < 2000 || Year.Value > 9999))
            {
                yield return new ValidationResult(
                    "Year must be a valid year.",
                    [nameof(Year)]);
            }

            if (ClientIds?.Any(id => id <= 0) == true)
            {
                yield return new ValidationResult(
                    "ClientIds must contain valid positive IDs.",
                    [nameof(ClientIds)]);
            }

            if (ProcessIds?.Any(id => id <= 0) == true)
            {
                yield return new ValidationResult(
                    "ProcessIds must contain valid positive IDs.",
                    [nameof(ProcessIds)]);
            }
        }
    }

}
