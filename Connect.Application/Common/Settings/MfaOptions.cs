using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Settings
{
    public class MfaOptions
    {

        public bool Enabled { get; set; } = true;
        public int OtpLength { get; set; } = 6;
        public int ExpiryMinutes { get; set; } = 5;
        public int MaxFailedAttempts { get; set; } = 5;
        public int ResendCooldownSeconds { get; set; } = 60;
        public int MaxResends { get; set; } = 3;
    }

    public static class MfaPurposes
    {
        public const string Login = "LOGIN";
        public const string PasswordRecovery = "PASSWORD_RECOVERY";

        public const string ChangePassword = "CHANGE_PASSWORD";
    }
}
