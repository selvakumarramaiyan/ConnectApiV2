using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Data;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Text.RegularExpressions;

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


       
        public async Task<USERS_MASTERS?> GetUserByValueAsync(string userInput, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            if (int.TryParse(userInput, out int userId))
            {
                parameters.Add("@UserId", userId, DbType.Int32);
            }
            else if (Regex.IsMatch(
                userInput ?? string.Empty,
                @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"))
            {
                parameters.Add("@Email", userInput, DbType.String, size: 320);
            }
            else
            {
                parameters.Add("@Username", userInput, DbType.String, size: 500);
            }

            return await dapperContext.ExecuteStoredProcedureSingleAsync<USERS_MASTERS>(
                StoredProcedureNames.Auth.SP_GetActiveUser,
                parameters,
                cancellationToken);
        }    
    
        public Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default)
        {
            return context.Users.AnyAsync(
                u => u.Username == username,
                cancellationToken);
        }

        public Task<bool> EmailExistsAsync( string email, int? excludeUserId = null, CancellationToken cancellationToken = default)
        {
            return context.Users.AnyAsync(
                u => u.Email == email &&
                     (!excludeUserId.HasValue ||
                      u.User_ID != excludeUserId.Value),
                cancellationToken);
        }

        public async Task SaveUserWithReportingManagerAsync( USERS_MASTERS user, int reportingManagerId, bool isNew, CancellationToken cancellationToken = default)
        {
            await using var transaction =
                await context.Database.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                if (isNew)
                {
                    await context.Users.AddAsync(
                        user, cancellationToken);
                }
                else
                {
                    context.Users.Update(user);
                }

                // Save first so a new user gets its generated User_ID.
                await context.SaveChangesAsync(cancellationToken);

                // Close the existing active reporting-manager assignment.
                var activeAssignments = context.ReportingManagers
                    .Where(rm =>
                        rm.UserID == user.User_ID &&
                        rm.Active);

                await activeAssignments.ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        rm => rm.Active, false),
                    cancellationToken);

                // 0 means no reporting manager.
                if (reportingManagerId > 0)
                {
                    await context.ReportingManagers.AddAsync(
                        new ReportingManagerMaster
                        {
                            UserID = user.User_ID,
                            Reporting_manager = reportingManagerId,
                            Active = true
                        },
                        cancellationToken);
                }

                await context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                logger.LogInformation(
                    "User saved using EF Core. UserId: {UserId}",
                    user.User_ID);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
        public async Task<bool> DeleteUserAsync( int userId, CancellationToken cancellationToken = default)
        {
            var user = await context.Users
                .FirstOrDefaultAsync(
                    u => u.User_ID == userId,
                    cancellationToken);

            if (user == null)
                return false;

            // Soft-delete user
            user.Active = false;

            // Deactivate reporting-manager mapping
            await context.ReportingManagers
                .Where(rm => rm.UserID == userId && rm.Active)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(rm => rm.Active, false),
                    cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return true;
        }


        private static DataTable BuildClientAvailabilityTable(
    IEnumerable<UserClientAvailabilityDto> items)
        {
            var table = new DataTable();

            // These names, order, and CLR types must match the SQL table type.
            table.Columns.Add("ClientID", typeof(string));
            table.Columns.Add("AvailabilityStatus", typeof(string));
            table.Columns.Add("AvailabilityStatusCode", typeof(int));

            foreach (var item in items)
            {
                table.Rows.Add(
                    item.ClientID,
                    item.AvailabilityStatus is null
                        ? DBNull.Value
                        : item.AvailabilityStatus,
                    item.AvailabilityStatusCode.HasValue
                        ? item.AvailabilityStatusCode.Value
                        : DBNull.Value);
            }

            return table;
        }


        public async Task<int> AssignClientAsync(
    int userId,
    UserClientAssignRequestDto request,
    int createdBy,
    CancellationToken cancellationToken = default)
        {
            var availabilityTable =
                BuildClientAvailabilityTable(request.ClientAvailability);

            var parameters = new DynamicParameters();

            parameters.Add("@UserID", userId, DbType.Int32);
            parameters.Add(
                "@ClientID",
                request.ClientID,
                DbType.String,
                size: 700);

            parameters.Add("@Active", request.Active, DbType.Int32);
            parameters.Add("@CreatedBy", createdBy, DbType.Int32);

            parameters.Add(
                "@ClientAvailability",
                availabilityTable.AsTableValuedParameter(
                    "dbo.UserClientAvailabilityType"));

            var result =
                await dapperContext.ExecuteStoredProcedureSingleAsync
                    <UserClientAssignmentResultDto>(
                        "dbo.SP_User_Client_Assign",
                        parameters,
                        cancellationToken);

            if (result is null || result.NewCID <= 0)
            {
                throw new InvalidOperationException(
                    "The stored procedure did not return a valid assignment ID.");
            }

            return result.NewCID;
        }

        public async Task<int> UpdateClientAsync( int userId,  int clientId, bool isPermanent,   CancellationToken cancellationToken = default)
        {
            var parameters = new
            {
                UserId = userId,
                ClientId = clientId,
                IsPermanent = isPermanent
            };

            return await dapperContext.ExecuteStoredProcedureNonQueryAsync(
                "SP_User_Client_Update",
                parameters,
                cancellationToken);
        }

        public async Task<int> UpdateClientAsync(
    int userId,
    UserClientUpdateRequestDto request,
    int updatedBy,
    CancellationToken cancellationToken = default)
        {
            var availabilityTable =
                BuildClientAvailabilityTable(request.ClientAvailability);

            var parameters = new DynamicParameters();

            parameters.Add("@UserID", userId, DbType.Int32);
            parameters.Add(
                "@ClientID",
                request.ClientID,
                DbType.String,
                size: 700);

            parameters.Add("@UpdatedBy", updatedBy, DbType.Int32);

            parameters.Add(
                "@ClientAvailability",
                availabilityTable.AsTableValuedParameter(
                    "dbo.UserClientAvailabilityType"));

            var result =
                await dapperContext.ExecuteStoredProcedureSingleAsync
                    <UserClientAssignmentResultDto>(
                        "dbo.SP_User_Client_Update",
                        parameters,
                        cancellationToken);

            if (result is null || result.CID <= 0)
            {
                throw new InvalidOperationException(
                    "The stored procedure did not return a valid assignment ID.");
            }

            return result.CID;
        }

        public Task<bool> ExistsAsync(string userId, int clientId) =>
           context.UserProcessAssignment
                   .AnyAsync(x => x.UserID == userId && x.ClientID == clientId && x.Active);

        public Task<UserProcessAssignment?> GetActiveAsync(string userId, int clientId) =>
            context.UserProcessAssignment
                    .FirstOrDefaultAsync(x => x.UserID == userId && x.ClientID == clientId && x.Active);

        public async Task AddAsync(UserProcessAssignment entity) =>
            await context.UserProcessAssignment.AddAsync(entity);

        public void Update(UserProcessAssignment entity) =>
            context.UserProcessAssignment.Update(entity);

    }
}
