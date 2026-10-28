using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Settings
{
    public sealed class AwsSmsSettings
    {
        public const string SectionName = "AwsSmsSettings";

        public string Region { get; set; } = string.Empty;

        public string AccessKeyId { get; set; } = string.Empty;

        public string SecretAccessKey { get; set; } = string.Empty;
    }
}
