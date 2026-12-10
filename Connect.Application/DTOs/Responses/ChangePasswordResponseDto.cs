using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ChangePasswordResponseDto
    {
        public bool MfaRequired { get; set; }
        public bool PasswordChanged { get; set; }
        public Guid? MfaChallengeId { get; set; }
        public string? MaskedEmail { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? OtpExpiresAt { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))] 
        public DateTime? ResendAvailableAt { get; set; }

    }
}
