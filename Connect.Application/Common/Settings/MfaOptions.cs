using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Settings
{
    public class MfaOptions
    {
        public int OtpLength { get; set; } = 6;
        public int OtpExpiryMinutes { get; set; } = 5;
        public int MaxFailedAttempts { get; set; } = 5;
        public int MaxResends { get; set; } = 3;
        public int ResendCooldownSeconds { get; set; } = 30;
        public string OtpHmacSecret { get; set; } = default!;   // keep in secrets / key vault
    }
}
