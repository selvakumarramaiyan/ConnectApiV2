using Connect.Application.Common.Converters;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ForgotPasswordResponseDto
    {
        public bool MfaRequired { get; set; }
        public Guid? MfaChallengeId { get; set; }
        public string? MaskedEmail { get; set; }
        public DateTime? OtpExpiresAt { get; set; }
        public DateTime? ResendAvailableAt { get; set; }
    }
}
