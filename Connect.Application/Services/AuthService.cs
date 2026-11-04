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
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mail;

namespace Connect.Application.Services
{
    public class AuthService(IAuthRepository authRepository, IUserRepository userRepository, IPasswordVerifier passwordVerifier , IJwtTokenService jwtTokenService , ICommunicationFactory communicationFactory , IOptions<ConnectSettings> connectSettings , IHttpContextAccessor httpContextAccessor , IGeoLocationService geoLocationInfo , IUnitOfWork unitOfWork , IOtpService otpService,IOptions<MfaOptions> mfaOptions , ILogger<AuthService> logger ,ITemplateRenderer templateRenderer) : IAuthService
    {
        public async Task<ServiceResultInfo<LoginResponseDto>> LoginAsync( LoginRequestDto request, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | Login | Login request received. | UserInput : {request.UserInput}", request.UserInput);

            // 2. Get the user.
            var user = await userRepository.GetUserByValueAsync(request.UserInput, cancellationToken);

            // 3. Validate the account and stored password.
            if (user is null)
            {
                logger.LogWarning("STEP:[2] | Login | User not found.");
                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid username or password.", HttpStatusCode.Unauthorized);
            }

            logger.LogInformation("STEP:[2] | Login | User Has been Identified. UserId: {UserId}", user.User_ID);

            if (user.Active != true || string.IsNullOrEmpty(user.Password))
            {
                logger.LogWarning(
                    "STEP:[3] | Login | Account not eligible. UserId: {UserId}, Active: {Active}, HasPassword: {HasPassword}",
                    user.User_ID, user.Active, !string.IsNullOrEmpty(user.Password));

                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid username or password.", HttpStatusCode.Unauthorized);
            }

            // 4. Verify the submitted password.
            if (!passwordVerifier.VerifyPassword(user.Password, request.Password))
            {
                logger.LogWarning("STEP:[4] | Login | Password verification failed. UserId: {UserId}", user.User_ID);
                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid username or password.", HttpStatusCode.Unauthorized);
            }

            logger.LogInformation("STEP:[4] | Login | Password verified. UserId: {UserId}", user.User_ID);

            // 4a. Password expiry check.
            if (IsPasswordExpired(user.PwdModifiedOn))
            {
                logger.LogWarning(
                    "STEP:[4a] | Login | Password expired. UserId: {UserId}, PwdModifiedOn: {PwdModifiedOn}",
                    user.User_ID, user.PwdModifiedOn);

                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Your password has expired. Please reset your password to continue.",
                    HttpStatusCode.Forbidden);
            }

            // 5. Apply the security protocol / POSH assessment check.
            if (await ApplySecurityProtocolLoginCheckAsync(user.User_ID, cancellationToken))
            {
                logger.LogWarning("STEP:[5] | Login | Access denied by security protocol / POSH check. UserId: {UserId}",
                    user.User_ID);

                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Access denied due to security protocol or POSH assessment requirements.",
                    HttpStatusCode.Forbidden);
            }

            logger.LogInformation("STEP:[5] | Login | Security protocol check passed. UserId: {UserId}", user.User_ID);

            // 6. MFA branch.
            if (user.IsMFA?? false)
            {
                var clientIp = GetClientIp();

                var isTrustedIp = !string.IsNullOrWhiteSpace(clientIp) &&
                    await authRepository.HasActiveLoginFromIpAsync(
                        user.User_ID, clientIp, cancellationToken);

                if (!isTrustedIp)
                {
                    logger.LogInformation(
                        "STEP:[6] | Login | MFA required. Starting challenge. UserId: {UserId}, IP: {Ip}",
                        user.User_ID, clientIp);

                    return await StartMfaAsync(user, cancellationToken);
                }

                logger.LogInformation(
                    "STEP:[6] | Login | Known IP with active history, MFA skipped. UserId: {UserId}, IP: {Ip}",
                    user.User_ID, clientIp);
            }

            logger.LogInformation("STEP:[6] | Login | MFA not required. UserId: {UserId}", user.User_ID);

            // 7. Issue tokens.
            var loginResponse = await IssueTokensAsync(user, cancellationToken);

            logger.LogInformation("STEP:[7] | Login | Tokens issued. UserId: {UserId}", user.User_ID);

            // 8. Return success.
            logger.LogInformation("STEP:[8] | Login | Login successful. UserId: {UserId}", user.User_ID);

            return ServiceResultInfo<LoginResponseDto>.SuccessResult(
                "Login successful.", loginResponse, HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | RefreshToken | Refresh request received.");

            // 2. Hash the refresh token received from the client.
            var oldTokenHash = jwtTokenService.HashRefreshToken(request.RefreshToken);

            // 3. Find and validate the stored token.
            var storedToken = await authRepository.GetRefreshTokenByHashAsync(oldTokenHash, cancellationToken);

            if (storedToken is null)
            {
                logger.LogWarning("STEP:[2] | RefreshToken | Token not found.");
                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid or expired refresh token.", HttpStatusCode.Unauthorized);
            }

            if (storedToken.RevokedAt.HasValue)
            {
                // A revoked token being presented again can indicate token theft or replay.
                logger.LogWarning(
                    "STEP:[2] | RefreshToken | Revoked token presented (possible reuse). UserId: {UserId}, RevokedAt: {RevokedAt}",
                    storedToken.UserId, storedToken.RevokedAt);

                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid or expired refresh token.", HttpStatusCode.Unauthorized);
            }

            if (storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                logger.LogWarning("STEP:[2] | RefreshToken | Token expired. UserId: {UserId}, ExpiresAt: {ExpiresAt}",
                    storedToken.UserId, storedToken.ExpiresAt);

                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid or expired refresh token.", HttpStatusCode.Unauthorized);
            }

            logger.LogInformation("STEP:[2] | RefreshToken | Stored token valid. UserId: {UserId}", storedToken.UserId);

            // 4. Validate the user account.
            var user = await userRepository.GetUserByValueAsync(storedToken.UserId.ToString(), cancellationToken);

            if (user is null || user.Active != true)
            {
                logger.LogWarning("STEP:[3] | RefreshToken | Account missing or inactive. UserId: {UserId}",
                    storedToken.UserId);

                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid or expired refresh token.", HttpStatusCode.Unauthorized);
            }

            logger.LogInformation("STEP:[3] | RefreshToken | Account validated. UserId: {UserId}", user.User_ID);

            // 5. Generate replacement tokens.
            var loginResponse = CreateTokenLoginResponse(user);
            var newTokenHash = jwtTokenService.HashRefreshToken(loginResponse.RefreshToken);

            logger.LogInformation("STEP:[4] | RefreshToken | Replacement tokens generated. UserId: {UserId}", user.User_ID);

            // 6. Revoke the old token and save the replacement atomically.
            var rotated = await authRepository.RotateRefreshTokenAsync(
                oldTokenHash, newTokenHash, user.User_ID,
                loginResponse.RefreshTokenExpiresAt, cancellationToken);

            if (!rotated)
            {
                // Usually a concurrent request already used this token.
                logger.LogWarning(
                    "STEP:[5] | RefreshToken | Rotation failed (token already used or revoked concurrently). UserId: {UserId}",
                    user.User_ID);

                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid or expired refresh token.", HttpStatusCode.Unauthorized);
            }

            logger.LogInformation("STEP:[5] | RefreshToken | Token rotated. UserId: {UserId}, NewExpiresAt: {ExpiresAt}",
                user.User_ID, loginResponse.RefreshTokenExpiresAt);

            // 7. Return replacement tokens only after rotation succeeds.
            logger.LogInformation("STEP:[6] | RefreshToken | Token refreshed successfully. UserId: {UserId}", user.User_ID);

            return ServiceResultInfo<LoginResponseDto>.SuccessResult(
                "Token refreshed successfully.", loginResponse, HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<ForgotPasswordResponseDto>> ForgotPasswordAsync(ForgotPasswordRequestDto request, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | ForgotPassword | Password recovery request received.");

            var user = await userRepository.GetUserByValueAsync(request.UserInput, cancellationToken);

            if (user is null)
            {
                logger.LogWarning("STEP:[2] | ForgotPassword | No eligible account found.");

                return ServiceResultInfo<ForgotPasswordResponseDto>.ErrorResult(
                    "The given email address is invalid!", HttpStatusCode.BadRequest);
            }

            logger.LogInformation("STEP:[2] | ForgotPassword | Account found. UserId: {UserId}, MfaEnabled: {IsMfa}",
                user.User_ID, user.IsMFA);

            // MFA on: send the OTP and stop. The password is NOT sent yet.
            if (user.IsMFA ?? false)
            {
                logger.LogInformation("STEP:[3] | ForgotPassword | MFA required. Creating challenge. UserId: {UserId}",
                    user.User_ID);

                var (c, error, code) = await CreateAndSendChallengeAsync(
                    user, MfaPurposes.PasswordRecovery, cancellationToken);

                if (c is null)
                {
                    logger.LogWarning("STEP:[4] | ForgotPassword | Challenge failed. UserId: {UserId}, Reason: {Reason}",
                        user.User_ID, error);

                    return ServiceResultInfo<ForgotPasswordResponseDto>.ErrorResult(error!, code);
                }

                logger.LogInformation(
                    "STEP:[4] | ForgotPassword | OTP sent. UserId: {UserId}, ChallengeId: {ChallengeId}, Channel: {Channel}",
                    user.User_ID, c.MfaChallengeId, c.Channel);

                var now = DateTime.Now;
                return ServiceResultInfo<ForgotPasswordResponseDto>.SuccessResult(
                    "OTP sent.",
                    new ForgotPasswordResponseDto
                    {
                        MfaRequired = true,
                        MfaChallengeId = c.MfaChallengeId,
                        MaskedEmail = string.IsNullOrWhiteSpace(user.Email) ? null : MfaMasking.MaskEmail(user.Email),
                        MaskedPhone = string.IsNullOrWhiteSpace(user.Phone) ? null : MfaMasking.MaskPhone(user.Phone),
                        OtpExpiresAt = c.ExpiresOn,
                        ResendAvailableAt = now.AddSeconds(mfaOptions.Value.ResendCooldownSeconds)
                    },
                    HttpStatusCode.OK);
            }

            // MFA off: original behaviour.
            logger.LogInformation("STEP:[3] | ForgotPassword | MFA not required. Sending recovered password. UserId: {UserId}",
                user.User_ID);

            await SendRecoveredPasswordAsync(user, cancellationToken);

            logger.LogInformation("STEP:[4] | ForgotPassword | Recovered password sent. UserId: {UserId}",
                user.User_ID);

            return ServiceResultInfo<ForgotPasswordResponseDto>.SuccessResult(
                "The password has been sent to your email address.",
                new ForgotPasswordResponseDto { MfaRequired = false },
                HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<bool>> LogoutAsync(LogoutRequestDto request, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | Logout | Logout request received.");

            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                logger.LogWarning("STEP:[2] | Logout | Refresh token not supplied.");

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
                logger.LogInformation(
                    "STEP:[2] | Logout | Token unknown or already revoked. Returning success (idempotent). UserId: {UserId}",
                    storedToken?.UserId);

                return ServiceResultInfo<bool>.SuccessResult(
                    "Logged out successfully.",
                    true,
                    HttpStatusCode.OK);
            }

            logger.LogInformation("STEP:[2] | Logout | Stored token found. UserId: {UserId}", storedToken.UserId);

            // 4. Revoke the token so it can no longer be used for refresh.
            await authRepository.LogoutRefreshTokenAsync(
                storedToken.UserId,
                tokenHash,
                cancellationToken);

            logger.LogInformation("STEP:[3] | Logout | Refresh token revoked. UserId: {UserId}", storedToken.UserId);

            // 5. Done.
            logger.LogInformation("STEP:[4] | Logout | Logout successful. UserId: {UserId}", storedToken.UserId);

            return ServiceResultInfo<bool>.SuccessResult(
                "Logged out successfully.",
                true,
                HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<LoginResponseDto>> VerifyMfaAsync(VerifyMfaRequestDto request, CancellationToken ct = default)
        {
            logger.LogInformation("STEP:[1] | MfaVerify | Verification request received. ChallengeId: {ChallengeId}",
                request.MfaChallengeId);

            var (c, error, code) = await ConsumeOtpAsync(
                request.MfaChallengeId, request.Otp, MfaPurposes.Login, ct);

            if (c is null)
            {
                logger.LogWarning("STEP:[2] | MfaVerify | OTP rejected. ChallengeId: {ChallengeId}, Reason: {Reason}",
                    request.MfaChallengeId, error);

                return ServiceResultInfo<LoginResponseDto>.ErrorResult(error!, code);
            }

            logger.LogInformation("STEP:[2] | MfaVerify | OTP accepted. UserId: {UserId}", c.UserId);

            var user = await userRepository.GetUserByValueAsync(c.UserId.ToString(), ct);
            if (user is null || user.Active != true)
            {
                logger.LogWarning("STEP:[3] | MfaVerify | Account missing or inactive after OTP. UserId: {UserId}",
                    c.UserId);

                return ServiceResultInfo<LoginResponseDto>.ErrorResult(
                    "Invalid username or password.", HttpStatusCode.Unauthorized);
            }

            logger.LogInformation("STEP:[3] | MfaVerify | Account validated. Issuing tokens. UserId: {UserId}", user.User_ID);

            var tokens = await IssueTokensAsync(user, ct);

            logger.LogInformation("STEP:[4] | MfaVerify | Tokens issued. Login successful. UserId: {UserId}", user.User_ID);

            return ServiceResultInfo<LoginResponseDto>.SuccessResult("Login successful.", tokens, HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<LoginResponseDto>> ResendMfaAsync(ResendMfaRequestDto request, CancellationToken ct = default)
        {
            logger.LogInformation("STEP:[1] | MfaResend | Resend requested. ChallengeId: {ChallengeId}",
                request.MfaChallengeId);

            var o = mfaOptions.Value;
            var now = DateTime.Now;

            var c = await authRepository.GetMfaChallengeAsync(request.MfaChallengeId, ct);

            if (c is null || !c.Active || c.IsUsed || c.FailedAttempts >= o.MaxFailedAttempts)
            {
                logger.LogWarning(
                    "STEP:[2] | MfaResend | Session not valid. ChallengeId: {ChallengeId}, Found: {Found}, Active: {Active}, IsUsed: {IsUsed}, FailedAttempts: {FailedAttempts}",
                    request.MfaChallengeId, c is not null, c?.Active, c?.IsUsed, c?.FailedAttempts);

                return MfaFail("Verification session is no longer valid. Please sign in again.",
                               HttpStatusCode.Unauthorized);
            }

            logger.LogInformation("STEP:[2] | MfaResend | Challenge valid. UserId: {UserId}, ResendCount: {ResendCount}",
                c.UserId, c.ResendCount);

            if (c.ResendCount >= o.MaxResends)
            {
                logger.LogWarning("STEP:[3] | MfaResend | Maximum resend limit reached. UserId: {UserId}, ResendCount: {ResendCount}",
                    c.UserId, c.ResendCount);

                return MfaFail("Maximum resend limit reached. Please sign in again.", HttpStatusCode.TooManyRequests);
            }

            if (c.LastSentOn is { } last && now < last.AddSeconds(o.ResendCooldownSeconds))
            {
                var wait = (int)Math.Ceiling((last.AddSeconds(o.ResendCooldownSeconds) - now).TotalSeconds);

                logger.LogWarning("STEP:[3] | MfaResend | Resend cooldown active. UserId: {UserId}, WaitSeconds: {Wait}",
                    c.UserId, wait);

                return MfaFail($"Please wait {wait} second(s) before requesting another code.",
                               HttpStatusCode.TooManyRequests);
            }

            var user = await userRepository.GetUserByValueAsync(c.UserId.ToString(), ct);
            if (user is null || user.Active != true)
            {
                logger.LogWarning("STEP:[4] | MfaResend | Account missing or inactive. UserId: {UserId}", c.UserId);

                return MfaFail("Verification session is no longer valid. Please sign in again.",
                               HttpStatusCode.Unauthorized);
            }

            // New OTP replaces the old hash, so the previous code stops working.
            var otp = otpService.GenerateOtp();
            c.OtpHash = otpService.HashOtp(c.MfaChallengeId, c.UserId, otp);
            c.ExpiresOn = now.AddMinutes(o.ExpiryMinutes);
            c.LastSentOn = now;
            c.ResendCount += 1;
            c.ModifiedOn = now;
            await unitOfWork.SaveChangesAsync(ct);

            logger.LogInformation("STEP:[4] | MfaResend | New OTP generated and saved. UserId: {UserId}, ResendCount: {ResendCount}",
                c.UserId, c.ResendCount);

            if (!await SendOtpAsync(user, otp, c.Channel, ct))
            {
                logger.LogWarning("STEP:[5] | MfaResend | OTP delivery failed. UserId: {UserId}, Channel: {Channel}",
                    c.UserId, c.Channel);

                return MfaFail("Unable to send the verification code. Please try again.",
                               HttpStatusCode.ServiceUnavailable);
            }

            logger.LogInformation("STEP:[5] | MfaResend | OTP resent. UserId: {UserId}, ChallengeId: {ChallengeId}, Channel: {Channel}",
                c.UserId, c.MfaChallengeId, c.Channel);

            return ServiceResultInfo<LoginResponseDto>.SuccessResult(
                "OTP sent.", BuildOtpSentResponse(c, user, now), HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<bool>> VerifyForgotPasswordAsync(VerifyMfaRequestDto request, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | ForgotPasswordVerify | Verification request received. ChallengeId: {ChallengeId}",
                request.MfaChallengeId);

            var (c, error, code) = await ConsumeOtpAsync(
                request.MfaChallengeId, request.Otp, MfaPurposes.PasswordRecovery, cancellationToken);

            if (c is null)
            {
                logger.LogWarning("STEP:[2] | ForgotPasswordVerify | OTP rejected. ChallengeId: {ChallengeId}, Reason: {Reason}",
                    request.MfaChallengeId, error);

                return ServiceResultInfo<bool>.ErrorResult(error!, code);
            }

            logger.LogInformation("STEP:[2] | ForgotPasswordVerify | OTP accepted. UserId: {UserId}", c.UserId);

            // Re-load the account; it may have been disabled since step 1.
            // If GetUserForPasswordRecoveryAsync applies extra filters, add a by-id version with the same filters.
            var user = await userRepository.GetUserByValueAsync(c.UserId.ToString(), cancellationToken);
            if (user is null || user.Active != true)
            {
                logger.LogWarning("STEP:[3] | ForgotPasswordVerify | Account missing or inactive after OTP. UserId: {UserId}",
                    c.UserId);

                return ServiceResultInfo<bool>.ErrorResult(
                    "Invalid or expired verification code.", HttpStatusCode.Unauthorized);
            }

            logger.LogInformation("STEP:[3] | ForgotPasswordVerify | Account validated. Sending recovered password. UserId: {UserId}",
                user.User_ID);

            await SendRecoveredPasswordAsync(user, cancellationToken);

            logger.LogInformation("STEP:[4] | ForgotPasswordVerify | Recovered password sent. UserId: {UserId}",
                user.User_ID);

            return ServiceResultInfo<bool>.SuccessResult(
                "The password has been sent to your registered email address Or registered Phone number.", true, HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<ChangePasswordResponseDto>> ChangePasswordAsync( ChangePasswordRequestDto request,CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | ChangePassword | Request received.");

            // 2. Get the user.
            var user = await userRepository.GetUserByValueAsync(request.UserInput, cancellationToken);

            // 3. Validate account and current password.
            if (user is null ||
                user.Active != true ||
                string.IsNullOrEmpty(user.Password) ||
                !passwordVerifier.VerifyPassword(user.Password, request.CurrentPassword))
            {
                logger.LogWarning("STEP:[3] | ChangePassword | Invalid credentials.");
                return ServiceResultInfo<ChangePasswordResponseDto>.ErrorResult(
                    "Invalid username or current password.", HttpStatusCode.Unauthorized);
            }

            // 4. New password checks.
            if (string.IsNullOrWhiteSpace(request.NewPassword))
                return ServiceResultInfo<ChangePasswordResponseDto>.ErrorResult(
                    "New password is required.", HttpStatusCode.BadRequest);

            if (passwordVerifier.VerifyPassword(user.Password, request.NewPassword))
                return ServiceResultInfo<ChangePasswordResponseDto>.ErrorResult(
                    "New password must be different from the current password.", HttpStatusCode.BadRequest);


            // 5. MFA (always required for password change when enabled, no trusted-IP skip).
            if (user.IsMFA ?? false)
            {
                // 5a. No OTP yet: create and send the challenge, then stop.
                if (request.MfaChallengeId is null || string.IsNullOrWhiteSpace(request.Otp))
                {
                    var (challenge, error, code) = await CreateAndSendChallengeAsync(user, MfaPurposes.ChangePassword, cancellationToken);

                    if (challenge is null)
                    {
                        logger.LogWarning("STEP:[5a] | ChangePassword | Challenge failed. UserId: {UserId}", user.User_ID);
                        return ServiceResultInfo<ChangePasswordResponseDto>.ErrorResult(error!, code);
                    }

                    logger.LogInformation("STEP:[5a] | ChangePassword | MFA challenge sent. UserId: {UserId}", user.User_ID);

                    return ServiceResultInfo<ChangePasswordResponseDto>.SuccessResult(
                        "Verification code sent.",
                        new ChangePasswordResponseDto
                        {
                            
                            MfaRequired = true,
                            MfaChallengeId = challenge.MfaChallengeId,
                            MaskedEmail = challenge.Channel is "EMAIL" or "BOTH" && !string.IsNullOrWhiteSpace(user.Email)
                             ? MfaMasking.MaskEmail(user.Email) : null,
                                                MaskedPhone = challenge.Channel is "SMS" or "BOTH" && !string.IsNullOrWhiteSpace(user.Phone)
                             ? MfaMasking.MaskPhone(user.Phone) : null,
                            OtpExpiresAt = challenge.ExpiresOn,
                            ResendAvailableAt = DateTime.Now.AddSeconds(mfaOptions.Value.ResendCooldownSeconds)
                        },
                        HttpStatusCode.OK);
                }

                // 5b. OTP supplied: verify it.
                var (consumed, otpError, otpCode) = await ConsumeOtpAsync(
                    request.MfaChallengeId.Value,  request.Otp, MfaPurposes.ChangePassword, cancellationToken);

                if (consumed is null)
                {
                    logger.LogWarning("STEP:[5b] | ChangePassword | OTP rejected. UserId: {UserId}", user.User_ID);
                    return ServiceResultInfo<ChangePasswordResponseDto>.ErrorResult(otpError!, otpCode);
                }

                logger.LogInformation("STEP:[5b] | ChangePassword | OTP verified. UserId: {UserId}", user.User_ID);
            }

            // 6. Save the encrypted value as received.
            var updated = await authRepository.ChangePasswordAsync(
                user.User_ID, request.NewPassword, cancellationToken);

            if (!updated)
            {
                logger.LogError("STEP:[6] | ChangePassword | Update failed. UserId: {UserId}", user.User_ID);
                return ServiceResultInfo<ChangePasswordResponseDto>.ErrorResult(
                    "Unable to change password.", HttpStatusCode.InternalServerError);
            }

            logger.LogInformation("STEP:[6] | ChangePassword | Password changed. UserId: {UserId}", user.User_ID);

            return ServiceResultInfo<ChangePasswordResponseDto>.SuccessResult(
                "Password changed successfully. Please log in with your new password.",
                new ChangePasswordResponseDto { PasswordChanged = true },
                HttpStatusCode.OK);
        }





        // Helpers method -----------------------------------------------------
        private async Task<LoginResponseDto> IssueTokensAsync(USERS_MASTERS user, CancellationToken ct)
        {
            var loginResponse = CreateTokenLoginResponse(user);

            var refreshTokenHash = jwtTokenService.HashRefreshToken(loginResponse.RefreshToken);
            await authRepository.SaveRefreshTokenAsync(
                user.User_ID, refreshTokenHash, loginResponse.RefreshTokenExpiresAt, ct);

            await SaveLoginHistoryAsync(user.User_ID, user.Username ?? string.Empty, GetClientIp(), ct);
            return loginResponse;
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
                user.Username ?? string.Empty,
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
        private Task<bool> ApplySecurityProtocolLoginCheckAsync(int userId, CancellationToken cancellationToken)
        {
            var today = DateTime.Today;

            return authRepository.ApplySecurityProtocolLoginCheckAsync(
                userId,
                today,
                cancellationToken);
        }
        private async Task SendRecoveredPasswordAsync(USERS_MASTERS user, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(user.Password))
                throw new InvalidOperationException("The user does not have a recoverable stored password.");

            var password = passwordVerifier.Decrypt(user.Password);

            if (string.IsNullOrEmpty(password))
                throw new InvalidOperationException("Password decryption did not return a password.");

            var (sendEmail, sendSms, recipientEmail) = ResolveChannels(user);

            if (!sendEmail && !sendSms)
                throw new InvalidOperationException("The account has no valid email address or phone number.");

            var anySent = false;

            if (sendEmail)
            {
                try
                {
                    await SendRecoveredPasswordEmailAsync(user, recipientEmail!, password, ct);
                    anySent = true;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Password recovery email failed for user {UserId}", user.User_ID);
                }
            }

            if (sendSms)
            {
                try
                {
                    await SendRecoveredPasswordSmsAsync(user, password, ct);
                    anySent = true;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Password recovery SMS failed for user {UserId}", user.User_ID);
                }
            }

            if (!anySent)
                throw new InvalidOperationException("The recovered password could not be delivered on any channel.");

            using var auditCancellation = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            await authRepository.InsertPasswordRetrievalLogAsync(
                sendEmail ? recipientEmail! : user.Phone!,
                password,
                auditCancellation.Token);
        }
        private async Task SendRecoveredPasswordEmailAsync(USERS_MASTERS user, string recipientEmail, string password, CancellationToken cancellationToken)
        {
            var body = await templateRenderer.RenderAsync(
                "PasswordRecovery.html",
                BuildRecoveryValues(user, password),
                cancellationToken);

            var provider = communicationFactory.GetProvider(CommunicationChannel.Email);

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
        private static bool TryGetSingleRecoveryEmail(string? value, out string email)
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
        private static string? Truncate(string? value, int maxLength) =>
           string.IsNullOrEmpty(value) || value.Length <= maxLength ? value : value[..maxLength];
        private Dictionary<string, string?> BuildRecoveryValues(USERS_MASTERS user, string password)
        {
            var employeeName = $"{user.First_Name} {user.Last_Name}".Trim();

            return new Dictionary<string, string?>
            {
                ["EmployeeName"] = string.IsNullOrWhiteSpace(employeeName) ? "User" : employeeName,
                ["Password"] = password,
                ["LoginUrl"] = connectSettings.Value.LoginUrl
            };
        }
        private async Task SendRecoveredPasswordSmsAsync(USERS_MASTERS user, string password, CancellationToken cancellationToken)
        {
            var body = await templateRenderer.RenderAsync(
                "PasswordRecoverySms.txt",
                BuildRecoveryValues(user, password),
                cancellationToken);

            var provider = communicationFactory.GetProvider(CommunicationChannel.Sms);

            await provider.SendAsync(
                new CommunicationMessage
                {
                    PhoneNumber = user.Phone,
                    CountryCode = user.CountryCode,
                    Subject = "Connect Password",
                    Body = body.Trim(),      // the .txt file may end with a newline
                    IsBodyHtml = false
                },
                cancellationToken);
        }
        private async Task<ServiceResultInfo<LoginResponseDto>> StartMfaAsync(USERS_MASTERS user, CancellationToken ct)
        {
            var (c, error, code) = await CreateAndSendChallengeAsync(user, MfaPurposes.Login, ct);

            return c is null
                ? ServiceResultInfo<LoginResponseDto>.ErrorResult(error!, code)
                : ServiceResultInfo<LoginResponseDto>.SuccessResult(
                      "OTP sent.", BuildOtpSentResponse(c, user, DateTime.Now), HttpStatusCode.OK);
        }
        private async Task<(MfaChallenge? Challenge, string? Error, HttpStatusCode Code)> CreateAndSendChallengeAsync(USERS_MASTERS user, string purpose, CancellationToken ct)
        {
            var hasEmail = !string.IsNullOrWhiteSpace(user.Email);
            var hasPhone = !string.IsNullOrWhiteSpace(user.Phone) && !string.IsNullOrWhiteSpace(user.CountryCode);

            if (!hasEmail && !hasPhone)
                return (null, "No contact details available for verification. Please contact support.",
                        HttpStatusCode.BadRequest);

            var (sendEmail, sendSms, _) = ResolveChannels(user);

            if (!sendEmail && !sendSms)
                return (null, "No contact details available for verification. Please contact support.",
                        HttpStatusCode.BadRequest);

            var channel = sendEmail && sendSms ? "BOTH" : sendEmail ? "EMAIL" : "SMS";
            var now = DateTime.Now;
            var otp = otpService.GenerateOtp();
            var challengeId = Guid.NewGuid();

            var challenge = new MfaChallenge
            {
                MfaChallengeId = challengeId,
                UserId = user.User_ID,
                Purpose = purpose,
                Channel = channel,
                Destination = null,
                OtpHash = otpService.HashOtp(challengeId, user.User_ID, otp),
                ExpiresOn = now.AddMinutes(mfaOptions.Value.ExpiryMinutes),
                LastSentOn = now,
                Active = true,
                CreatedOn = now
            };

            await authRepository.InvalidateActiveChallengesAsync(user.User_ID, purpose, now, ct);
            await authRepository.AddMfaChallengeAsync(challenge, ct);
            await unitOfWork.SaveChangesAsync(ct);

            if (!await SendOtpAsync(user, otp, channel, ct))
            {
                await authRepository.DeactivateChallengeAsync(challengeId, DateTime.Now, ct);
                return (null, "Unable to send the verification code. Please try again.",
                        HttpStatusCode.ServiceUnavailable);
            }

            return (challenge, null, HttpStatusCode.OK);
        }
        private async Task<bool> SendOtpAsync(USERS_MASTERS user, string otp, string channel, CancellationToken ct)
        {
            var fullName = $"{user.First_Name} {user.Last_Name}".Trim();
            var values = new Dictionary<string, string?>
            {
                ["UserName"] = string.IsNullOrWhiteSpace(fullName) ? "User" : fullName,
                ["Otp"] = otp,
                ["ExpiryMinutes"] = mfaOptions.Value.ExpiryMinutes.ToString()
            };

            var sendEmail = channel is "EMAIL" or "BOTH";
            var sendSms = channel is "SMS" or "BOTH";
            var anySent = false;

            if (sendSms)
            {
                if (string.IsNullOrWhiteSpace(user.Phone) || string.IsNullOrWhiteSpace(user.CountryCode))
                {
                    logger.LogWarning("MFA SMS requested but phone is missing for user {UserId}", user.User_ID);
                }
                else
                {
                    try
                    {
                        var smsBody = await templateRenderer.RenderAsync("MfaOtp.txt", values, ct);

                        await communicationFactory.GetProvider(CommunicationChannel.Sms).SendAsync(
                            new CommunicationMessage
                            {
                                PhoneNumber = user.Phone,
                                CountryCode = user.CountryCode,
                                Subject = "Verification Code",
                                Body = smsBody,
                                IsBodyHtml = false
                            }, ct);

                        anySent = true;
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "MFA SMS failed for user {UserId}", user.User_ID);
                    }
                }
            }

            if (sendEmail)
            {
                if (string.IsNullOrWhiteSpace(user.Email))
                {
                    logger.LogWarning("MFA email requested but email is missing for user {UserId}", user.User_ID);
                }
                else
                {
                    try
                    {
                        var htmlBody = await templateRenderer.RenderAsync("MfaOtp.html", values, ct);

                        await communicationFactory.GetProvider(CommunicationChannel.Email).SendAsync(
                            new CommunicationMessage
                            {
                                Recipient = user.Email,
                                Subject = "Your Connect verification code",
                                Body = htmlBody,
                                IsBodyHtml = true
                            }, ct);

                        anySent = true;
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "MFA email failed for user {UserId}", user.User_ID);
                    }
                }
            }

            return anySent;   // success if at least one requested channel delivered
        }
        private LoginResponseDto BuildOtpSentResponse(MfaChallenge c, USERS_MASTERS user, DateTime now) => new()
        {
            UserId = user.User_ID,
            MfaRequired = true,
            MfaChallengeId = c.MfaChallengeId,
            MaskedEmail = c.Channel is "EMAIL" or "BOTH" && !string.IsNullOrWhiteSpace(user.Email)
         ? MfaMasking.MaskEmail(user.Email) : null,
            MaskedPhone = c.Channel is "SMS" or "BOTH" && !string.IsNullOrWhiteSpace(user.Phone)
         ? MfaMasking.MaskPhone(user.Phone) : null,
            OtpExpiresAt = c.ExpiresOn,
            ResendAvailableAt = now.AddSeconds(mfaOptions.Value.ResendCooldownSeconds)
        };
        private async Task<(MfaChallenge? Challenge, string? Error, HttpStatusCode Code)> ConsumeOtpAsync(Guid challengeId, string otp, string purpose, CancellationToken ct)
        {
            const string generic = "Invalid or expired verification code.";
            var o = mfaOptions.Value;
            var now = DateTime.Now;

            var c = await authRepository.GetMfaChallengeAsync(challengeId, ct);

            // Purpose check: a login OTP can never complete a password recovery (and vice versa).
            if (c is null || !c.Active || c.IsUsed || c.Purpose != purpose)
                return (null, generic, HttpStatusCode.Unauthorized);

            if (now > c.ExpiresOn)
            {
                await authRepository.DeactivateChallengeAsync(c.MfaChallengeId, now, ct);
                return (null, "Verification code has expired. Please request a new one.", HttpStatusCode.Unauthorized);
            }

            if (c.FailedAttempts >= o.MaxFailedAttempts)
            {
                await authRepository.DeactivateChallengeAsync(c.MfaChallengeId, now, ct);
                return (null, "Too many failed attempts. Please start again.", HttpStatusCode.TooManyRequests);
            }

            if (!otpService.Verify(c.MfaChallengeId, c.UserId, otp, c.OtpHash))
            {
                var attempts = await authRepository.IncrementFailedAttemptsAsync(c.MfaChallengeId, now, ct);

                if (attempts >= o.MaxFailedAttempts)
                {
                    await authRepository.DeactivateChallengeAsync(c.MfaChallengeId, now, ct);
                    return (null, "Too many failed attempts. Please start again.", HttpStatusCode.TooManyRequests);
                }

                return (null, $"Incorrect code. {o.MaxFailedAttempts - attempts} attempt(s) remaining.",
                        HttpStatusCode.Unauthorized);
            }

            // Atomic: only one concurrent request can consume the challenge.
            if (!await authRepository.TryMarkChallengeUsedAsync(c.MfaChallengeId, now, ct))
                return (null, generic, HttpStatusCode.Unauthorized);

            return (c, null, HttpStatusCode.OK);
        }
        private static ServiceResultInfo<LoginResponseDto> MfaFail(string message, HttpStatusCode code)
            => ServiceResultInfo<LoginResponseDto>.ErrorResult(message, code);
        private (bool Email, bool Sms, string? EmailAddress) ResolveChannels(USERS_MASTERS user)
        {
            var hasEmail = TryGetSingleRecoveryEmail(user.Email, out var emailAddress);
            var hasPhone = !string.IsNullOrWhiteSpace(user.Phone) && !string.IsNullOrWhiteSpace(user.CountryCode);

            // Flag on AND a usable contact detail.
            var email = user.EmailNotify == true && hasEmail;
            var sms = user.TextNotify == true && hasPhone;

            // Both flags off (or the flagged channel has no contact): fall back to whatever
            // is available, so the user is never locked out of login or recovery.
            if (!email && !sms)
            {
                email = hasEmail;
                sms = hasPhone;
            }

            return (email, sms, hasEmail ? emailAddress : null);
        }
        private bool IsPasswordExpired(DateTime? pwdModifiedOn)
        {
            // Never set: treat as expired so the user is forced to set a password.
            if (!pwdModifiedOn.HasValue)
                return true;

            return pwdModifiedOn.Value.AddDays(connectSettings.Value.PasswordExpiryDays) < DateTime.Now;
        }
        private async Task<int> SaveLoginHistoryAsync(int uId, string userName, string iPAddress, CancellationToken cancellationToken = default)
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
        private string GetClientIp()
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
    }
}
