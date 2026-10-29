using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Settings
{
    public class ConnectSettings
    {
        public const string SectionName = "ConnectSettings";

        public string LoginUrl { get; set; } = string.Empty;
        public string LearnHubUrl { get; set; } = string.Empty;

        public string[] AllowedOrigins { get; set; } = Array.Empty<string>();

        public int PasswordExpiryDays { get; set; } = 90;
    }
}
