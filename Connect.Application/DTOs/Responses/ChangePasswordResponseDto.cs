using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.DTOs.Responses
{
    public class ChangePasswordResponseDto
    {
        public bool MfaRequired { get; set; }
        public bool PasswordChanged { get; set; }
        public Guid? MfaChallengeId { get; set; }
        public string? MaskedEmail { get; set; }
        public string? MaskedPhone { get; set; }
        public DateTime? OtpExpiresAt { get; set; }
        public DateTime? ResendAvailableAt { get; set; } 
    }
}
