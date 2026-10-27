using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Models
{
    public class CommunicationMessage
    {
        public CommunicationChannel Channel { get; set; }

        public string Recipient { get; set; } = string.Empty;

        public string? Subject { get; set; }

        public string Body { get; set; } = string.Empty;

        public string? Cc { get; set; }

        public string? Bcc { get; set; }

        public bool IsBodyHtml { get; set; } = true;

        public string? PhoneNumber { get; set; }

        public string? CountryCode { get; set; } = "+91";

    }
}
