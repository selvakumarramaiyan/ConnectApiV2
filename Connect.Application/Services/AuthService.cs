using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.Common.Settings;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Connect.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mail;

namespace Connect.Application.Services
{
    public class AuthService(IAuthRepository authRepository, IPasswordVerifier passwordVerifier , IJwtTokenService jwtTokenService , ICommunicationFactory communicationFactory , IOptions<ConnectSettings> connectSettings , IHttpContextAccessor httpContextAccessor , IGeoLocationService geoLocationInfo , IUnitOfWork unitOfWork) : IAuthService
    {
        public async Task<ServiceResultInfo<LoginResponseDto>> LoginAsync( LoginRequestDto request,  CancellationToken cancellationToken = default)
        {
       
            // 2. Get the user.
            var user = await authRepository.GetUserByUsernameAsync(
                request.UserInput,
                cancellationToken);

            // 3. Validate the account and stored password.
            if (user is null ||
                user.Active != true ||
                string.IsNullOrEmpty(user.Password))
            {
                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid username or password.",
                    HttpStatusCode.Unauthorized);
            }

            // 4. Verify the submitted password.
            var isValidPassword = passwordVerifier.VerifyPassword(
                user.Password,
                request.Password);

            if (!isValidPassword)
            {
                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid username or password.",
                    HttpStatusCode.Unauthorized);
            }

            // 5. Apply the security protocol / POSH assessment check.
            var shouldDenyAccess = await ApplySecurityProtocolLoginCheckAsync(
                user.User_ID,
                cancellationToken);

            if (shouldDenyAccess)
            {
                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Access denied due to security protocol or POSH assessment requirements.",
                    HttpStatusCode.Forbidden);
            }

            // 6. Generate tokens and prepare the response.
            var loginResponse = CreateTokenLoginResponse(user);

            // 7. Save only the refresh-token hash.
            var refreshTokenHash = jwtTokenService.HashRefreshToken(
                loginResponse.RefreshToken);

            await authRepository.SaveRefreshTokenAsync(
                user.User_ID,
                refreshTokenHash,
                loginResponse.RefreshTokenExpiresAt,
                cancellationToken);
            //8. save Login History 
            var value =await SaveLoginHistoryAsync(user.User_ID, user.Username, GetClientIp());

            // 9. Return success after the save completes.
            return ServiceResultInfo<LoginResponseDto>.SuccessResult(
                "Login successful.",
                loginResponse,
                HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<LoginResponseDto>> RefreshTokenAsync( RefreshTokenRequestDto request,CancellationToken cancellationToken = default)
        {
           
            // 2. Hash the refresh token received from the client.
            var oldTokenHash = jwtTokenService.HashRefreshToken(
                request.RefreshToken);

            // 3. Find and validate the stored token.
            var storedToken = await authRepository.GetRefreshTokenByHashAsync(
                oldTokenHash,
                cancellationToken);

            if (storedToken is null ||
                storedToken.RevokedAt.HasValue ||
                storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid or expired refresh token.",
                    HttpStatusCode.Unauthorized);
            }

            // 4. Validate the user account.
            var user = await authRepository.GetActiveUser(
                storedToken.UserId,
                cancellationToken);

            if (user is null || user.Active != true)
            {
                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid or expired refresh token.",
                    HttpStatusCode.Unauthorized);
            }

            // 5. Generate replacement tokens and prepare the response.
            var loginResponse = CreateTokenLoginResponse(user);

            var newTokenHash = jwtTokenService.HashRefreshToken(
                loginResponse.RefreshToken);

            // 6. Revoke the old token and save the replacement atomically.
            var rotated = await authRepository.RotateRefreshTokenAsync(
                oldTokenHash,
                newTokenHash,
                user.User_ID,
                loginResponse.RefreshTokenExpiresAt,
                cancellationToken);

            if (!rotated)
            {
                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid or expired refresh token.",
                    HttpStatusCode.Unauthorized);
            }

            // 7. Return replacement tokens only after rotation succeeds.
            return ServiceResultInfo<LoginResponseDto>.SuccessResult(
                "Token refreshed successfully.",
                loginResponse,
                HttpStatusCode.OK);
        }

        private LoginResponseDto CreateTokenLoginResponse(USERS_MASTERS user)
        {
            // Prepare role claims using your existing role-ID format.
            var roles = new[] { user.Role_Id.ToString() }
                .OfType<string>()
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            // Generate access and refresh tokens.
            var tokens = jwtTokenService.GenerateTokens(
                user.User_ID.ToString(),
                user.Username,
                roles);

            return new LoginResponseDto
            {
                UserId = user.User_ID,
                UserRole = user.RoleName,
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshToken,
                TokenType = "Bearer",
                AccessTokenExpiresAt = tokens.AccessTokenExpiresAt,
                RefreshTokenExpiresAt = tokens.RefreshTokenExpiresAt
            };
        }

        private Task<bool> ApplySecurityProtocolLoginCheckAsync( int userId,CancellationToken cancellationToken)
        {
            var today = DateTime.Today;

            return authRepository.ApplySecurityProtocolLoginCheckAsync(
                userId,
                today,
                cancellationToken);
        }

        public async Task<ServiceResultInfo<bool>> ForgotPasswordAsync( ForgotPasswordRequestDto request, CancellationToken cancellationToken = default)
        {
            
            // Step 2: Get the active user and stored encrypted password.
            var user = await authRepository.GetUserForPasswordRecoveryAsync(
                request.UserInput,
                cancellationToken);

            if (user is null)
            {
                return ServiceResultInfo<bool>.ErrorResult(
                    "The given email address is invalid!",
                    HttpStatusCode.BadRequest);
            }

            // Send to the email stored against the account.
            if (!TryGetSingleRecoveryEmail(
                    user.Email,
                    out var recipientEmail))
            {
                throw new InvalidOperationException(
                    "The stored account email is not a single valid address.");
            }

            if (string.IsNullOrEmpty(user.Password))
            {
                throw new InvalidOperationException(
                    "The user does not have a recoverable stored password.");
            }

            // Step 3: Decrypt using the existing legacy implementation.
            var password = passwordVerifier.Decrypt(
                user.Password);

            if (string.IsNullOrEmpty(password))
            {
                throw new InvalidOperationException(
                    "Password decryption did not return a password.");
            }

            // Step 4: Send the current password by email.
            await SendRecoveredPasswordEmailAsync(
                user,
                recipientEmail,
                password,
                cancellationToken);

            // Step 5: Insert the password retrieval log after sending.
            // Finish this bounded log attempt even if the HTTP client disconnects
            // after the email operation has completed.
            using var auditCancellation =
                new CancellationTokenSource(TimeSpan.FromSeconds(30));

            await authRepository.InsertPasswordRetrievalLogAsync(
                user.Email,
                password,
                auditCancellation.Token);

            // Step 6: Return confirmation.
            return ServiceResultInfo<bool>.SuccessResult(
                "The password has been sent to your email address.",
                true,
                HttpStatusCode.OK);
        }

        private async Task SendRecoveredPasswordEmailAsync(USERS_MASTERS user, string recipientEmail,string password, CancellationToken cancellationToken)
        {
            var employeeName =
                $"{user.First_Name} {user.Last_Name}".Trim();

            var safeName = WebUtility.HtmlEncode(
                string.IsNullOrWhiteSpace(employeeName)
                    ? "User"
                    : employeeName);

            var safePassword = WebUtility.HtmlEncode(password);

            var safeLoginUrl = WebUtility.HtmlEncode(
                connectSettings.Value.LoginUrl);

            var templatePath = Path.Combine( AppContext.BaseDirectory,"Templates","PasswordRecovery.html");

            var body = await File.ReadAllTextAsync(
                templatePath,
                cancellationToken);

            body = body
                .Replace("{{EmployeeName}}", safeName, StringComparison.Ordinal)
                .Replace("{{Password}}", safePassword, StringComparison.Ordinal)
                .Replace("{{LoginUrl}}", safeLoginUrl, StringComparison.Ordinal);


            var provider = communicationFactory.GetProvider(
                CommunicationChannel.Email);

            await provider.SendAsync(
                new CommunicationMessage
                {
                    Recipient = recipientEmail,
                    Subject = "Connect Password",
                    Body = body,
                    IsBodyHtml = true
                },
                cancellationToken);
        }

        private static bool TryGetSingleRecoveryEmail( string? value, out string email)
        {
            email = value?.Trim() ?? string.Empty;

            return email.Length > 0 &&
                   email.Length <= 320 &&
                   new EmailAddressAttribute().IsValid(email) &&
                   MailAddress.TryCreate(email, out var address) &&
                   string.Equals(
                       address.Address,
                       email,
                       StringComparison.OrdinalIgnoreCase) &&
                   !email.Contains(',') &&
                   !email.Contains(';');
        }

        public async Task<ServiceResultInfo<bool>> LogoutAsync( LogoutRequestDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return ServiceResultInfo<bool>.ErrorResult(
                    "Refresh token is required.",
                    HttpStatusCode.BadRequest);
            }

            // 1. Hash the refresh token received from the client.
            var tokenHash = jwtTokenService.HashRefreshToken(request.RefreshToken);

            // 2. Find the stored token.
            var storedToken = await authRepository.GetRefreshTokenByHashAsync(
                tokenHash,
                cancellationToken);

            // 3. Unknown or already revoked token: the user is effectively logged out,
            //    so return success (idempotent) without revealing token state.
            if (storedToken is null || storedToken.RevokedAt.HasValue)
            {
                return ServiceResultInfo<bool>.SuccessResult(
                    "Logged out successfully.",
                    true,
                    HttpStatusCode.OK);
            }

            // 4. Revoke the token so it can no longer be used for refresh.
            await authRepository.LogoutRefreshTokenAsync(
                storedToken.UserId,
                tokenHash,
                cancellationToken);

            // 5. Done.
            return ServiceResultInfo<bool>.SuccessResult(
                "Logged out successfully.",
                true,
                HttpStatusCode.OK);
        }

        public string GetClientIp()
        {
            var context = httpContextAccessor.HttpContext;
            if (context is null)
                return string.Empty;

            string? ipAddress = null;

            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwardedFor))
            {
                ipAddress = forwardedFor.Split(',')[0].Trim();
            }

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                ipAddress = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            }

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                ipAddress = context.Connection.RemoteIpAddress?.ToString();
            }

            if (ipAddress == "::1")
            {
                ipAddress = "127.0.0.1";
            }

            if (!string.IsNullOrWhiteSpace(ipAddress) &&
                ipAddress.StartsWith("::ffff:", StringComparison.Ordinal))
            {
                ipAddress = ipAddress["::ffff:".Length..];
            }

            return ipAddress ?? string.Empty;
        }

        public async Task<int> SaveLoginHistoryAsync(int uId, string userName, string iPAddress, CancellationToken cancellationToken = default) 
        {
            var ipDetails = await geoLocationInfo.GetGeoLocationAsync(iPAddress);

            var history = new LoginHistory
            {
                Userid = uId,
                Username = Truncate(userName, 50),
                LoginDate = DateTime.Now,
                IpAddress = Truncate(iPAddress, 50),
                Active = 1,
                Country = Truncate(ipDetails?.Country ?? "Unknown", 100),
                City = Truncate(ipDetails?.City ?? "Unknown", 100),
                PostalCode = Truncate(ipDetails?.PostalCode ?? "Unknown", 20),
                Network = Truncate(ipDetails?.Network ?? "Unknown", 40),
                Connectiontype = Truncate(ipDetails?.connectiontype ?? "Unknown", 30),
                UserType = Truncate(ipDetails?.UserType ?? "Unknown", 30),
                ISP = Truncate(ipDetails?.Isp ?? "Unknown", 30),
                TimeZone = Truncate(ipDetails?.TimeZone ?? "Unknown", 30)
            };

            await authRepository.AddLoginHistoryAsync(history);
            return await unitOfWork.SaveChangesAsync(cancellationToken);   // returns rows affected
        }

        private static string? Truncate(string? value, int maxLength) =>
            string.IsNullOrEmpty(value) || value.Length <= maxLength ? value : value[..maxLength];
    }
}
