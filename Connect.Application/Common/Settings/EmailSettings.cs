using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Settings
{
    public class EmailSettings
    {
        public string SmtpHost { get; set; } = string.Empty;
        public int SmtpPort { get; set; } = 587;
        public string SmtpUsername { get; set; } = string.Empty;
        public string SmtpPassword { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public bool EnableSsl { get; set; } = true;
    }

    public class MailSettings
    {
        public const string SectionName = "MailSettings";

        public List<string> DefaultTo { get; set; } = new();
        public List<string> DefaultCc { get; set; } = new();
        public Dictionary<string, RecipientInfo> Recipients { get; set; } = new();
    }

    public class RecipientInfo
    {
        public string Name { get; set; } = string.Empty;
        public List<string> Emails { get; set; } = new();
    }
}
