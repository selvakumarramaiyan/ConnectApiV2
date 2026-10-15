using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using System.Data;

namespace Connect.Infrastructure.Repositories
{
    public class AuthRepository(DapperContext dapperContext) : IAuthRepository
    {
        public async Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Username", username, DbType.String, size: 500);

            return await dapperContext.ExecuteStoredProcedureSingleAsync<User>(StoredProcedureNames.Auth.sp_User_Login, parameters, cancellationToken);
        }
    }
}
