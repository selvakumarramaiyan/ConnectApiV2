using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Models
{
    public sealed class TokenResponse
    {
        public sealed class LoginTokenResponse
        {
            public string TokenType { get; init; } = "Bearer";

            public required string AccessToken { get; init; }

            public required string RefreshToken { get; init; }

            public required DateTime AccessTokenExpiresAtUtc { get; init; }

            public required DateTime RefreshTokenExpiresAtUtc { get; init; }
        }
        public sealed class RefreshTokenRotationResult
        {
            public bool Success { get; set; }
        }

        public sealed class RefreshTokenRecord
        {
            public int UserId { get; set; }

            public DateTime ExpiresAt { get; set; }

            public DateTime? RevokedAt { get; set; }
        }
    }
}
