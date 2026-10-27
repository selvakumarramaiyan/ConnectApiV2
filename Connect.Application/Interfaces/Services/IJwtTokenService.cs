using Connect.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static Connect.Application.Common.Models.TokenResponse;

namespace Connect.Application.Interfaces.Services
{
    public interface IJwtTokenService
    {
        LoginTokenResponse GenerateTokens(
            string userId,
            string username,
            IEnumerable<string> roles);

        string GenerateRefreshToken();

        string HashRefreshToken(string refreshToken);
    }
}
