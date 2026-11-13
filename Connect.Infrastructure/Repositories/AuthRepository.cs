using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.RegularExpressions;
using static Connect.Application.Common.Models.TokenResponse;
using static Connect.Infrastructure.StoredProcedures.StoredProcedureNames;

namespace Connect.Infrastructure.Repositories
{
    public class AuthRepository(DapperContext dapperContext, ConnectDBContext context) : IAuthRepository
    {


        public async Task SaveRefreshTokenAsync(int userId, string tokenHash, DateTime expiresAt, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Action", "SAVE", DbType.AnsiString, size: 10);
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@TokenHash", tokenHash, DbType.AnsiStringFixedLength, size: 64);
            parameters.Add("@ExpiresAt", expiresAt, DbType.DateTime);

            await dapperContext.ExecuteStoredProcedureNonQueryAsync(
                StoredProcedureNames.Auth.SP_ManageRefreshToken_Dig,
                parameters,
                cancellationToken);
        }

        public async Task<RefreshTokenRecord?> GetRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "@TokenHash",
                tokenHash,
                DbType.AnsiStringFixedLength,
                size: 64);

            return await dapperContext
                .ExecuteStoredProcedureSingleAsync<RefreshTokenRecord>(
                    StoredProcedureNames.Auth.SP_GetRefreshTokenByHash_Dig,
                    parameters,
                    cancellationToken);
        }

        public async Task<bool> RotateRefreshTokenAsync(string oldTokenHash, string newTokenHash, int userId, DateTime expiresAt, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Action", "ROTATE", DbType.AnsiString, size: 10);
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@TokenHash", oldTokenHash, DbType.AnsiStringFixedLength, size: 64);      // old token
            parameters.Add("@NewTokenHash", newTokenHash, DbType.AnsiStringFixedLength, size: 64);
            parameters.Add("@ExpiresAt", expiresAt, DbType.DateTime);

            var result = await dapperContext
                .ExecuteStoredProcedureSingleAsync<RefreshTokenRotationResult>(
                    StoredProcedureNames.Auth.SP_ManageRefreshToken_Dig,
                    parameters,
                    cancellationToken);

            if (result is null)
            {
                throw new InvalidOperationException(
                    "SP_RotateRefreshToken did not return a Success result.");
            }

            return result.Success;
        }

        public async Task<bool> ApplySecurityProtocolLoginCheckAsync(int userId, DateTime today, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "@UserId",
                userId,
                DbType.Int32);

            parameters.Add(
                "@Today",
                today.Date,
                DbType.Date);

            var result = await dapperContext
                .ExecuteStoredProcedureSingleAsync<dynamic>(
                    StoredProcedureNames.Auth.SP_ApplySecurityProtocolLoginCheck_Dig,
                    parameters,
                    cancellationToken);

            if (result is null)
            {
                throw new InvalidOperationException(
                    "SP_ApplySecurityProtocolLoginCheck_Dig did not return a result.");
            }

            return result?.ShouldDenyAccess ?? false;
        }

        public async Task InsertPasswordRetrievalLogAsync(string emailId, string givenPassword, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "@EmailID",
                emailId,
                DbType.String,
                size: 320);

            parameters.Add(
                "@GivenPassword",
                givenPassword,
                DbType.String,
                size: -1);

            await dapperContext.ExecuteStoredProcedureNonQueryAsync(
                StoredProcedureNames.Auth.SP_InsertPasswordRetrievalLog_Dig,
                parameters,
                cancellationToken);
        }

        public async Task<bool> LogoutRefreshTokenAsync(int userId, string tokenHash, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Action", "LOGOUT", DbType.AnsiString, size: 10);
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@TokenHash", tokenHash, DbType.AnsiStringFixedLength, size: 64);

            var result = await dapperContext
                .ExecuteStoredProcedureSingleAsync<RefreshTokenRotationResult>(
                    StoredProcedureNames.Auth.SP_ManageRefreshToken_Dig,
                    parameters,
                    cancellationToken);

            if (result is null)
            {
                throw new InvalidOperationException(
                    "SP_ManageRefreshToken (LOGOUT) did not return a Success result.");
            }

            return result.Success; // true = revoked, false = not found / already revoked
        }

        public async Task AddLoginHistoryAsync(Domain.Entities.LoginHistory history, CancellationToken cancellationToken = default)
        {
            await context.LoginHistories.AddAsync(history, cancellationToken);
        }

        public async Task AddMfaChallengeAsync(MfaChallenge challenge, CancellationToken ct = default)
    => await context.MfaChallenges.AddAsync(challenge, ct);

        public Task<MfaChallenge?> GetMfaChallengeAsync(Guid id, CancellationToken ct = default)
            => context.MfaChallenges.FirstOrDefaultAsync(x => x.MfaChallengeId == id, ct);

        // Only one live challenge per user.
        public Task InvalidateActiveChallengesAsync(int userId, string purpose, DateTime now, CancellationToken ct = default)
            => context.MfaChallenges
             .Where(x => x.UserId == userId && x.Purpose == purpose && x.Active && !x.IsUsed)
             .ExecuteUpdateAsync(s => s
             .SetProperty(x => x.Active, false)
             .SetProperty(x => x.ModifiedOn, now), ct);

        // Atomic: only ONE concurrent request can consume the challenge.
        public async Task<bool> TryMarkChallengeUsedAsync(Guid id, DateTime now, CancellationToken ct = default)
        {
            var rows = await context.MfaChallenges
                .Where(x => x.MfaChallengeId == id && x.Active && !x.IsUsed)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.IsUsed, true)
                    .SetProperty(x => x.Active, false)
                    .SetProperty(x => x.VerifiedOn, now)
                    .SetProperty(x => x.ModifiedOn, now), ct);
            return rows == 1;
        }

        // Atomic increment so parallel guesses cannot bypass the limit.
        public async Task<int> IncrementFailedAttemptsAsync(Guid id, DateTime now, CancellationToken ct = default)
        {
            await context.MfaChallenges
                .Where(x => x.MfaChallengeId == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.FailedAttempts, x => x.FailedAttempts + 1)
                    .SetProperty(x => x.ModifiedOn, now), ct);

            return await context.MfaChallenges.AsNoTracking()
                .Where(x => x.MfaChallengeId == id)
                .Select(x => x.FailedAttempts)
                .FirstAsync(ct);
        }

        public Task DeactivateChallengeAsync(Guid id, DateTime now, CancellationToken ct = default)
            => context.MfaChallenges
                .Where(x => x.MfaChallengeId == id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.Active, false)
                    .SetProperty(x => x.ModifiedOn, now), ct);

        public async Task<bool> HasActiveLoginFromIpAsync(int userId, string ipAddress, CancellationToken cancellationToken = default)
        {
            return await context.LoginHistories
                .AsNoTracking()
                .AnyAsync(h =>
                    h.Userid == userId &&
                    h.IpAddress == ipAddress &&
                    h.Active == 1,
                    cancellationToken);
        }

        public async Task<bool> ChangePasswordAsync(int userId, string newPasswordHash, CancellationToken cancellationToken = default)
        {
            var affected = await context.Users
                .Where(u => u.User_ID == userId && u.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(u => u.Password, newPasswordHash)
                    .SetProperty(u => u.PwdModifiedOn, DateTime.Now)
                    .SetProperty(u => u.Updateddate, DateTime.Now),
                    cancellationToken);

            return affected > 0;
        }
        public Task<bool> IsLockedAsync(int userId, CancellationToken ct) =>
            context.AccountLockouts.AsNoTracking()
                .AnyAsync(x => x.UserId == userId && x.IsLocked, ct);
        public async Task<(int FailedAttempts, bool IsLocked)> RegisterFailedLoginAsync(int userId, int maxAttempts, CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            // Atomic increment, so concurrent wrong-password requests can't undercount.
            var affected = await context.AccountLockouts
                .Where(x => x.UserId == userId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.FailedAttempts, x => x.FailedAttempts + 1)
                    .SetProperty(x => x.LastFailedOn, (DateTime?)now)
                    .SetProperty(x => x.IsLocked, x => x.FailedAttempts + 1 >= maxAttempts)
                    .SetProperty(x => x.LockedOn,
                        x => x.FailedAttempts + 1 >= maxAttempts && !x.IsLocked ? (DateTime?)now : x.LockedOn),
                    ct);

            if (affected == 0)
            {
                context.AccountLockouts.Add(new AccountLockout
                {
                    UserId = userId,
                    FailedAttempts = 1,
                    IsLocked = 1 >= maxAttempts,
                    LockedOn = 1 >= maxAttempts ? now : null,
                    LastFailedOn = now
                });
                await context.SaveChangesAsync(ct);
            }

            var row = await context.AccountLockouts.AsNoTracking()
                .FirstAsync(x => x.UserId == userId, ct);
            return (row.FailedAttempts, row.IsLocked);
        }

        public Task ResetFailedLoginsAsync(int userId, CancellationToken ct) =>
            context.AccountLockouts
                .Where(x => x.UserId == userId && x.FailedAttempts > 0 && !x.IsLocked)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.FailedAttempts, 0), ct);

        public Task UnlockAsync(int userId, CancellationToken ct) =>
            context.AccountLockouts
                .Where(x => x.UserId == userId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.FailedAttempts, 0)
                    .SetProperty(x => x.IsLocked, false)
                    .SetProperty(x => x.UnlockedOn, (DateTime?)DateTime.UtcNow), ct);
    }
}
