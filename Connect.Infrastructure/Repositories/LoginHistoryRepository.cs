using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using System.Data;

namespace Connect.Infrastructure.Repositories
{
    public class LoginHistoryRepository(DapperContext dapperContext) : ILoginHistoryRepository
    {
        public async Task<List<LoginHistoryResponseDto>> GetByUidAsync(int uid, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Uid", uid, DbType.Int32, ParameterDirection.Input);

            var result = await dapperContext.ExecuteStoredProcedureAsync<LoginHistoryResponseDto>(
                    StoredProcedureNames.LoginHistory.sp_GetLoginHistoryByUid, parameters, cancellationToken);

            return result.ToList();
        }
    }
}
