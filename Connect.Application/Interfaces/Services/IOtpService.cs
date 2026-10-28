using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Services
{
    public interface IOtpService
    {
        string GenerateOtp();
        string HashOtp(Guid challengeId, int userId, string otp);
        bool Verify(Guid challengeId, int userId, string otp, string storedHash);
    }
}
