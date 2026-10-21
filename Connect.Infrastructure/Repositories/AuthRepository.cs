using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using System.Data;
using static Connect.Application.Common.Models.TokenResponse;
using static Connect.Infrastructure.StoredProcedures.StoredProcedureNames;

namespace Connect.Infrastructure.Repositories
{
    public class AuthRepository(DapperContext dapperContext) : IAuthRepository
    {
        public async Task<USERS_MASTERS?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Username", username, DbType.String, size: 500);

            return await dapperContext.ExecuteStoredProcedureSingleAsync<USERS_MASTERS>(StoredProcedureNames.Auth.SP_GetActiveUser, parameters, cancellationToken);
        }

        public async Task<USERS_MASTERS?> GetActiveUser(int UserId, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", UserId, DbType.Int32);

            return await dapperContext.ExecuteStoredProcedureSingleAsync<USERS_MASTERS>(StoredProcedureNames.Auth.SP_GetActiveUser, parameters, cancellationToken);
        }

        public async Task SaveRefreshTokenAsync(int userId, string tokenHash,DateTime expiresAt, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@UserId", userId, DbType.Int32);
            parameters.Add("@TokenHash", tokenHash, DbType.AnsiStringFixedLength, size: 64);
            parameters.Add("@ExpiresAt", expiresAt, DbType.DateTime);

            await dapperContext.ExecuteStoredProcedureNonQueryAsync(
                StoredProcedureNames.Auth.SP_SaveRefreshToken,
                parameters,
                cancellationToken);
        }

        public async Task<RefreshTokenRecord?> GetRefreshTokenByHashAsync( string tokenHash, CancellationToken cancellationToken = default)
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

        public async Task<bool> RotateRefreshTokenAsync(string oldTokenHash,string newTokenHash,int userId,DateTime expiresAtUtc,CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "@OldTokenHash",
                oldTokenHash,
                DbType.AnsiStringFixedLength,
                size: 64);

            parameters.Add(
                "@NewTokenHash",
                newTokenHash,
                DbType.AnsiStringFixedLength,
                size: 64);

            parameters.Add(
                "@UserId",
                userId,
                DbType.Int32);

            parameters.Add(
                "@ExpiresAt",
                expiresAtUtc,
                DbType.DateTime);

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

        public async Task<bool> ApplySecurityProtocolLoginCheckAsync(int userId,DateTime today, CancellationToken cancellationToken = default)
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


        public async Task<USERS_MASTERS> GetUserForPasswordRecoveryAsync( string email, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "@Email",
                email,
                DbType.String,
                size: 320);

            return await dapperContext
                .ExecuteStoredProcedureSingleAsync<USERS_MASTERS>(
                    StoredProcedureNames.Auth.SP_GetActiveUser,
                    parameters,
                    cancellationToken);
        }

        public async Task InsertPasswordRetrievalLogAsync( string emailId,string givenPassword,CancellationToken cancellationToken = default)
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
    }
}
