using System.Globalization;

namespace Connect.Application.Common.Helpers
{
    public static class ProductionTimeValidator
    {
        private static readonly string[] TimeFormats =
        [
            "HH:mm",
            "HH:mm:ss",
            "H:mm",
            "H:mm:ss",
            "hh:mm tt",
            "hh:mm:ss tt",
            "h:mm tt",
            "h:mm:ss tt"
        ];

        // Production Create/Edit and Audit Create/Edit
        // Start Time must be earlier than End Time.
        public static string? ValidateRange(
            string? startTime,
            string? endTime,
            string startField,
            string endField)
        {
            if (string.IsNullOrWhiteSpace(startTime))
                return $"{startField} is required.";

            if (string.IsNullOrWhiteSpace(endTime))
                return $"{endField} is required.";

            if (!TryParseTime(startTime, out var start))
                return $"{startField} must be a valid time.";

            if (!TryParseTime(endTime, out var end))
                return $"{endField} must be a valid time.";

            if (start >= end)
                return $"{startField} must be earlier than {endField}.";

            return null;
        }

        // Production Resume and Audit Resume
        // Validate only the submitted End Time.
        public static string? ValidateSingle(
            string? value,
            string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return TryParseTime(value, out _)
                ? null
                : $"{fieldName} must be a valid time.";
        }

        private static bool TryParseTime(
            string value,
            out TimeOnly time)
        {
            return TimeOnly.TryParseExact(
                value.Trim(),
                TimeFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out time);
        }
    }
}
