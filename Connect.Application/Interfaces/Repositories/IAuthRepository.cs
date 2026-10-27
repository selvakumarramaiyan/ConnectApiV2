using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using static Connect.Application.Common.Models.TokenResponse;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IAuthRepository
    {
        Task<USERS_MASTERS?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default);
        Task<USERS_MASTERS?> GetActiveUser(int userId, CancellationToken cancellationToken = default);
        Task SaveRefreshTokenAsync(int userId,string tokenHash,DateTime expiresAtUtc,CancellationToken cancellationToken = default);
        Task<RefreshTokenRecord?> GetRefreshTokenByHashAsync(string tokenHash,CancellationToken cancellationToken = default);
        Task<bool> RotateRefreshTokenAsync(string oldTokenHash,string newTokenHash,int userId,DateTime expiresAtUtc,CancellationToken cancellationToken = default);
        Task<bool> ApplySecurityProtocolLoginCheckAsync(int userId,DateTime today,CancellationToken cancellationToken = default);
        Task<USERS_MASTERS?> GetUserForPasswordRecoveryAsync( string email, CancellationToken cancellationToken = default);
        Task InsertPasswordRetrievalLogAsync(string emailId,string givenPassword,CancellationToken cancellationToken = default);
        Task<bool> LogoutRefreshTokenAsync(int userId, string tokenHash, CancellationToken cancellationToken = default);
        Task AddLoginHistoryAsync(LoginHistory history, CancellationToken cancellationToken = default);
        Task AddMfaChallengeAsync(MfaChallenge challenge, CancellationToken ct = default);
        Task<MfaChallenge?> GetMfaChallengeAsync(Guid id, CancellationToken ct = default);
        Task InvalidateActiveChallengesAsync(int userId, string purpose, DateTime now, CancellationToken ct = default);
        Task<bool> TryMarkChallengeUsedAsync(Guid id, DateTime now, CancellationToken ct = default);
        Task<int> IncrementFailedAttemptsAsync(Guid id, DateTime now, CancellationToken ct = default);
        Task DeactivateChallengeAsync(Guid id, DateTime now, CancellationToken ct = default);
        Task<bool> HasActiveLoginFromIpAsync( int userId, string ipAddress, CancellationToken cancellationToken = default);
        Task<bool> ChangePasswordAsync(int userId, string newPasswordHash, CancellationToken cancellationToken = default);

    }
}
