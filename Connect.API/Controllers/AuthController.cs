using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Connect.API.Controllers
{

    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        // ---------- Sessions (login / logout) ----------

        /// <summary>Create a session (login).</summary>
        [AllowAnonymous]
        [HttpPost("sessions")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken ct)
            => (await authService.LoginAsync(request, ct)).ToActionResult();

        /// <summary>End the current session (revoke the refresh token).</summary>
        [AllowAnonymous]
        [HttpDelete("sessions/current")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request, CancellationToken ct)
            => (await authService.LogoutAsync(request, ct)).ToActionResult();

        // ---------- Tokens ----------

        /// <summary>Issue a new access/refresh token pair (rotation).</summary>
        [AllowAnonymous]
        [HttpPost("tokens")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto request, CancellationToken ct)
            => (await authService.RefreshTokenAsync(request, ct)).ToActionResult();

        // ---------- MFA ----------

        /// <summary>Verify an MFA code.</summary>
        [AllowAnonymous]
        [HttpPost("mfa/verifications")]
        public async Task<IActionResult> VerifyMfa([FromBody] VerifyMfaRequestDto request, CancellationToken ct)
            => (await authService.VerifyMfaAsync(request, ct)).ToActionResult();

        /// <summary>Create a new MFA challenge (resend the code).</summary>
        [AllowAnonymous]
        [HttpPost("mfa/challenges")]
        public async Task<IActionResult> ResendMfa([FromBody] ResendMfaRequestDto request, CancellationToken ct)
            => (await authService.ResendMfaAsync(request, ct)).ToActionResult();


        // ---------- Password reset Or Set  ----------

        /// <summary>Change the password (two steps when MFA is enabled).</summary>
        [AllowAnonymous]
        [HttpPost("passwordSet")]
        [ProducesResponseType(typeof(ChangePasswordResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> PasswordSetOrResetAsync([FromBody] PasswordSetOrResetRequestDto request, CancellationToken ct)
            => (await authService.PasswordSetOrResetAsync(request, ct)).ToActionResult();

        // ---------- Password Change ----------

        [HttpPut("passwordChange")]
        [ProducesResponseType(typeof(ChangePasswordResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> PasswordChangeAsync([FromBody] PasswordChangeRequestDto request, CancellationToken ct)
        {
            string userIdValue = int.TryParse(User.FindFirst("sub")?.Value, out var id).ToString();

            if (!string.IsNullOrEmpty(userIdValue))
                return Unauthorized();
            return (await authService.PasswordChangeAsync(userIdValue, request, ct)).ToActionResult();
        }

        [AllowAnonymous]
        [HttpPut("UserActivationAsync")]
        public async Task<IActionResult> UserActivationAsync( [FromQuery] int userId, [FromQuery] string emailAddress, CancellationToken ct)
        {
            return (await authService.UserActivationAsync( userId,emailAddress,ct)).ToActionResult();
        }

    }
}
