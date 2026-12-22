using Connect.Application.Common.Converters;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class LoginResponseDto
    {

        public int? UserId { get; set; }
        public int? UserRole { get; set; }
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;

        public string TokenType { get; set; } = "Bearer";
        public DateTime AccessTokenExpiresAt { get; set; }
        public DateTime RefreshTokenExpiresAt { get; set; }


        // ---- MFA (new) ----
        public bool MfaRequired { get; set; }
        public Guid? MfaChallengeId { get; set; }
        public string? MaskedEmail { get; set; }
        public DateTime? OtpExpiresAt { get; set; }
        public DateTime? ResendAvailableAt { get; set; }
    }

    public class VerifyMfaRequestDto
    {
        [Required(ErrorMessage = "MfaChallengeId is required.")]
        public Guid MfaChallengeId { get; set; }

        [Required(ErrorMessage = "Verification Code is required.")]
        public string Otp { get; set; } = default!;
    }

    public class ResendMfaRequestDto
    {
        [Required(ErrorMessage = "MfaChallengeId is required.")]
        public Guid MfaChallengeId { get; set; }
    }
}
