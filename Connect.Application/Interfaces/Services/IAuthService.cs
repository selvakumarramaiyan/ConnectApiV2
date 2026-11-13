using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ServiceResultInfo<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> LogoutAsync(LogoutRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<LoginResponseDto>> VerifyMfaAsync(VerifyMfaRequestDto request, CancellationToken ct = default);
        Task<ServiceResultInfo<LoginResponseDto>> ResendMfaAsync(ResendMfaRequestDto request, CancellationToken ct = default);
        Task<ServiceResultInfo<ChangePasswordResponseDto>> PasswordSetOrResetAsync(PasswordSetOrResetRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ChangePasswordResponseDto>> PasswordChangeAsync(string UserID, PasswordChangeRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> UserActivationAsync( int userId,string emailAddress,CancellationToken cancellationToken = default);

    }
}
