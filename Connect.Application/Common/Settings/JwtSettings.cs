using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Settings
{
    public sealed class JwtSettings
    {
        public const string SectionName = "JwtSettings";

        public string Issuer { get; init; } = string.Empty;

        public string Audience { get; init; } = string.Empty;

        public string SecretKey { get; init; } = string.Empty;

        public int AccessTokenExpirationMinutes { get; init; } = 15;

        public int RefreshTokenExpirationDays { get; init; } = 7;
    }
}
