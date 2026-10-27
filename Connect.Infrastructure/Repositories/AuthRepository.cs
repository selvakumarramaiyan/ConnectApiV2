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
        public async Task<USERS_MASTERS?> GetUserByUsernameAsync(string UserInput, CancellationToken cancellationToken = default)
        {
            return await GetUserByValueAsync(UserInput, cancellationToken);
        }

        public async Task<USERS_MASTERS?> GetActiveUser(int UserId, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", UserId, DbType.Int32);

            return await dapperContext.ExecuteStoredProcedureSingleAsync<USERS_MASTERS>(StoredProcedureNames.Auth.SP_GetActiveUser, parameters, cancellationToken);
        }

        public async Task SaveRefreshTokenAsync(int userId, string tokenHash, DateTime expiresAt, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Action", "SAVE", DbType.AnsiString, size: 10);
            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@TokenHash", tokenHash, DbType.AnsiStringFixedLength, size: 64);
            parameters.Add("@ExpiresAt", expiresAt, DbType.DateTime);

            await dapperContext.ExecuteStoredProcedureNonQueryAsync(
                StoredProcedureNames.Auth.SP_SaveRefreshToken,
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
                    StoredProcedureNames.Auth.SP_GetRefreshTokenByHash,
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
                    StoredProcedureNames.Auth.SP_RotateRefreshToken,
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

        public async Task<USERS_MASTERS?> GetUserForPasswordRecoveryAsync(string email, CancellationToken cancellationToken = default)
        {          

            return await GetUserByValueAsync (email, cancellationToken);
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
                    StoredProcedureNames.Auth.SP_LogoutRefreshToken,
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

        public async Task<USERS_MASTERS?> GetUserByValueAsync( string UserInput, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            bool isEmail = Regex.IsMatch(
                UserInput ?? string.Empty,
                @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$");

            if (isEmail)
            {
                parameters.Add("@Email", UserInput, DbType.String, size: 320);
            }
            else
            {
                parameters.Add("@Username", UserInput, DbType.String, size: 500);
            }

            return await dapperContext.ExecuteStoredProcedureSingleAsync<USERS_MASTERS>(
                StoredProcedureNames.Auth.SP_GetActiveUser,
                parameters,
                cancellationToken);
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

        public async Task<bool> HasActiveLoginFromIpAsync( int userId, string ipAddress, CancellationToken cancellationToken = default)
        {
            return await context.LoginHistories
                .AsNoTracking()
                .AnyAsync(h =>
                    h.Userid == userId &&
                    h.IpAddress == ipAddress &&
                    h.Active == 1,
                    cancellationToken);
        }

        public async Task<bool> ChangePasswordAsync(int userId,string newPasswordHash,CancellationToken cancellationToken = default)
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
    }
}
