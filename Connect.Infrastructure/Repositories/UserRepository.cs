using Connect.Application.Interfaces.Data;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories
{
    public class UserRepository(ConnectDBContext context, DapperContext dapperContext,
        ILogger<UserRepository> logger) : IUserRepository
    {
        public async Task<IEnumerable<USERS_MASTERS>> GetUsersAsync(CancellationToken cancellationToken = default)
        {
            return await context.Users.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<USERS_MASTERS?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await context.Users.FirstOrDefaultAsync(x => x.User_ID == id, cancellationToken);
        }

        public async Task AddAsync(USERS_MASTERS user, CancellationToken cancellationToken = default)
        {
            await context.Users.AddAsync(user, cancellationToken);
        }

        public async Task<DataSet> GetUserTimeSpendAsync(int userId, CancellationToken cancellationToken = default)
        {
            logger.LogDebug("Executing UserTimeSpend stored procedure. UserId: {UserId}", userId);

            var dataSet = await dapperContext.ExecuteStoredProcedureDataSetAsync(
                    StoredProcedureNames.UserTimeSpend.sp_GetUserTimeSpendDetails,
                    new { UserId = userId }, cancellationToken);

            if (dataSet.Tables.Count != 2)
            {
                throw new DataException("UserTimeSpend stored procedure must return two result sets.");
            }

            logger.LogDebug("UserTimeSpend query completed. UserId: {UserId}, Users: {UserCount}, Records: {RecordCount}",
                userId, dataSet.Tables[0].Rows.Count, dataSet.Tables[1].Rows.Count);

            return dataSet;
        }

        public async Task<DataTable> GetActiveUsersAsync(CancellationToken cancellationToken = default)
        {
            logger.LogDebug("Executing GetActiveUsers stored procedure.");

            var dataTable = await dapperContext.ExecuteStoredProcedureDataTableAsync(
                    StoredProcedureNames.Users.sp_GetActiveUsers, cancellationToken: cancellationToken);

            logger.LogDebug("GetActiveUsers completed. Rows: {RowCount}", dataTable.Rows.Count);

            return dataTable;
        }
    }
}
