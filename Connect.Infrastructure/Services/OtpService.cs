using Connect.Application.Common.Settings;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Connect.Infrastructure.Services
{
    public sealed class OtpService(IOptions<MfaOptions> options) : IOtpService
    {
        private readonly MfaOptions _opt = options.Value;

        public string GenerateOtp()
        {
            var max = (int)Math.Pow(10, _opt.OtpLength);
            return RandomNumberGenerator.GetInt32(0, max).ToString($"D{_opt.OtpLength}");
        }

        public string HashOtp(Guid challengeId, int userId, string otp)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes($"{challengeId:N}:{userId}:{otp}"));
            return Convert.ToHexString(bytes).ToLowerInvariant();   // 64 hex chars
        }

        public bool Verify(Guid challengeId, int userId, string otp, string storedHash)
        {
            var computed = Encoding.ASCII.GetBytes(HashOtp(challengeId, userId, otp));
            var stored = Encoding.ASCII.GetBytes(storedHash?.Trim().ToLowerInvariant() ?? "");
            return computed.Length == stored.Length &&
                   CryptographicOperations.FixedTimeEquals(computed, stored);
        }
    }
}
