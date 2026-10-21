using Connect.Application.Common.Models;
using Connect.Application.Common.Settings;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static Connect.Application.Common.Models.TokenResponse;


namespace Connect.Infrastructure.Services
{
    public sealed class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _settings;
        private readonly SigningCredentials _signingCredentials;

        public JwtTokenService(IOptions<JwtSettings> options)
        {
            _settings = options.Value;

            if (string.IsNullOrWhiteSpace(_settings.SecretKey) ||
                Encoding.UTF8.GetByteCount(_settings.SecretKey) < 32)
            {
                throw new InvalidOperationException(
                    "JWT signing key must contain at least 32 UTF-8 bytes.");
            }

            if (string.IsNullOrWhiteSpace(_settings.Issuer) ||
                string.IsNullOrWhiteSpace(_settings.Audience))
            {
                throw new InvalidOperationException(
                    "JWT issuer and audience must be configured.");
            }

            if (_settings.AccessTokenExpirationMinutes is < 1 or > 60 ||
                _settings.RefreshTokenExpirationDays is < 1 or > 90)
            {
                throw new InvalidOperationException(
                    "JWT token expiration settings are invalid.");
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_settings.SecretKey));

            _signingCredentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);
        }

        public LoginTokenResponse GenerateTokens( string userId,
            string username,
            IEnumerable<string> roles)
        {
            var now = DateTime.UtcNow;

            var accessExpiry = now.AddMinutes(
                _settings.AccessTokenExpirationMinutes);

            var refreshExpiry = now.AddDays(
                _settings.RefreshTokenExpirationDays);

            var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.UniqueName, username),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat,
                new DateTimeOffset(now).ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

            foreach (var role in roles.Distinct(StringComparer.Ordinal))
            {
                claims.Add(new Claim("role", role));
            }

            var jwt = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                notBefore: now,
                expires: accessExpiry,
                signingCredentials: _signingCredentials);

            var accessToken = new JwtSecurityTokenHandler()
                .WriteToken(jwt);

            var refreshToken = GenerateRefreshToken();

            return new LoginTokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAtUtc = accessExpiry,
                RefreshTokenExpiresAtUtc = refreshExpiry
            };
        }

        public string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes);
        }

        public string HashRefreshToken(string refreshToken)
        {
            var bytes = Encoding.UTF8.GetBytes(refreshToken);

            var hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }
    }
}
