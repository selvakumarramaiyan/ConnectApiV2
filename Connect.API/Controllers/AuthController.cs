using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
             => (await authService.LoginAsync(request, cancellationToken)).ToActionResult();
      
        [AllowAnonymous]
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto request, CancellationToken cancellationToken)
              => (await authService.RefreshTokenAsync(request, cancellationToken)).ToActionResult();

        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request, CancellationToken ct)
        => (await authService.ForgotPasswordAsync(request, ct)).ToActionResult();

        [AllowAnonymous]
        [HttpPost("forgot-password/verify")]
        public async Task<IActionResult> VerifyForgotPassword([FromBody] VerifyMfaRequestDto request, CancellationToken ct)
            => (await authService.VerifyForgotPasswordAsync(request, ct)).ToActionResult();

        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request, CancellationToken cancellationToken)
             => (await authService.LogoutAsync(request, cancellationToken)).ToActionResult();
       

        [HttpPost("mfa/verify")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyMfa([FromBody] VerifyMfaRequestDto request, CancellationToken ct)
            => (await authService.VerifyMfaAsync(request, ct)).ToActionResult();

        [HttpPost("mfa/resend")]
        [AllowAnonymous]
        public async Task<IActionResult> ResendMfa([FromBody] ResendMfaRequestDto request, CancellationToken ct)
            => (await authService.ResendMfaAsync(request, ct)).ToActionResult();
    }
}
