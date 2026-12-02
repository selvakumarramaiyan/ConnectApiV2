using AutoMapper;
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
    public class UserRepository(ConnectDBContext context, DapperContext dapperContext,ILogger<UserRepository> logger) : IUserRepository
    {       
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
                StoredProcedureNames.Users.SP_GetActiveUser_Dig,
                parameters,
                cancellationToken);
        }
        public Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default)
        {
            return context.Users.AnyAsync(
                u => u.Username == username && u.Active == true,
                cancellationToken);
        }
        public async Task<USERS_MASTERS?> GetUserByIdAsync( int userId, CancellationToken ct)
        {
            return await context.Users
                .FirstOrDefaultAsync(x => x.User_ID == userId, ct);
        }
        public Task<bool> EmailExistsAsync( string email, int? excludeUserId = null, CancellationToken cancellationToken = default)
        {
            return context.Users.AnyAsync(
                u => u.Email == email &&  u.Active == true &&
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
                // Get the existing active reporting-manager assignment.
                var activeAssignment = await context.ReportingManagers
                    .FirstOrDefaultAsync(
                        rm => rm.UserID == user.User_ID && rm.Active==1,
                        cancellationToken);

                // If the reporting manager is already the same, do nothing.
                if (activeAssignment?.Reporting_manager != reportingManagerId)
                {
                    // Close the existing active assignment.
                    if (activeAssignment != null)
                    {
                        activeAssignment.Active = 0;
                    }

                    // 0 means no reporting manager.
                    if (reportingManagerId > 0)
                    {
                        await context.ReportingManagers.AddAsync(
                            new ReportingManagerMaster
                            {
                                UserID = user.User_ID,
                                Reporting_manager = reportingManagerId,
                                Active = 1
                            },
                            cancellationToken);
                    }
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
                .Where(rm => rm.UserID == userId && rm.Active==1)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(rm => rm.Active, 0),
                    cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return true;
        }
        private static DataTable BuildClientAvailabilityTable(IEnumerable<UserClientAvailabilityDto> items)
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
        public async Task<int> AssignClientAsync(int userId, UserClientAssignRequestDto request, int createdBy, CancellationToken cancellationToken = default)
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
                         StoredProcedureNames.Users.SP_User_Client_Assign,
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
                StoredProcedureNames.Users.SP_User_Client_Update,
                parameters,
                cancellationToken);
        }
        public async Task<int> UpdateClientAsync(int userId,UserClientUpdateRequestDto request, int updatedBy,CancellationToken cancellationToken = default)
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
        public Task<bool> UserProcessExistsAsync(string userId, int clientId) =>
           context.UserProcessAssignment
                   .AnyAsync(x => x.UserID == userId && x.ClientID == clientId && x.Active);
        public Task<UserProcessAssignment?> GetActiveAsync(string userId, int clientId) =>
            context.UserProcessAssignment
                    .FirstOrDefaultAsync(x => x.UserID == userId && x.ClientID == clientId && x.Active);
        public async Task UserProcessAddAsync(UserProcessAssignment entity) =>
            await context.UserProcessAssignment.AddAsync(entity);
        public void UserProcessUpdate(UserProcessAssignment entity) =>
            context.UserProcessAssignment.Update(entity);
        public async Task<PagedResponseDto<UserResponseDto>> GetGridAsync(int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active=true, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetGridAsync | Fetching user grid. Page: {Page}, PageSize: {PageSize}, Active: {Active}",page, pageSize, active);

            try
            {
                var parameters = new DynamicParameters();

                parameters.Add("@Page", page, DbType.Int32);
                parameters.Add("@PageSize", pageSize, DbType.Int32);
                parameters.Add("@Search", search, DbType.String);
                parameters.Add("@SortBy", sortBy, DbType.String);
                parameters.Add("@SortDirection", sortDirection, DbType.String);
                parameters.Add(
                    "@Active",
                    active == true ? true : (object)DBNull.Value,
                    DbType.Boolean);

                logger.LogInformation(
                    "STEP:[2] | GetGridAsync | Executing stored procedure. StoredProcedure: {StoredProcedure}",
                    StoredProcedureNames.Users.SP_GetUserGrid_Dig);      


                using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(StoredProcedureNames.Users.SP_GetUserGrid_Dig, parameters, cancellationToken);


                // Result 1: User records
                var userDtos = (await result.ReadAsync<UserResponseDto>())
                    .ToList();

                // Result 2: Total count
                var totalCount = await result.ReadFirstAsync<int>();

                // Result 3: Grid columns
                var columns = (await result.ReadAsync<GridColumnDto>())
                    .ToList();

                // Result 4: Grid actions
                var actionRows = (await result.ReadAsync<GridActionRow>())
                    .ToList();

                var actions = actionRows.Select(x => new GridActionDto
                {
                    Label = x.Label,
                    Type = x.Type,
                    Method = x.Method,
                    Variant = x.Variant ?? string.Empty,
                    Icon = x.Icon ?? string.Empty,
                    HideWhen = string.IsNullOrWhiteSpace(x.HideWhenField)
                        ? null
                        : new ActionHideWhenDto
                        {
                            Field = x.HideWhenField,
                            Value = x.HideWhenEquals
                        }
                }).ToList();

                // Result 5: Grid filters
                var filterRows = (await result.ReadAsync<GridFilterRow>())
                    .ToList();

                var filters = filterRows.Select(x => new GridFilterDto
                {
                    Field = x.Field,
                    Label = x.Label,
                    InputType = x.InputType,
                    Format = x.Format,
                    DropdownFunction = x.DropdownFunction,
                    IsRequired = x.IsRequired,
                    DefaultValue = x.DefaultValue
                }).ToList();

                logger.LogInformation(
                    "STEP:[3] | GetGridAsync | Result sets read. Users: {UserCount}, TotalCount: {TotalCount}, Columns: {ColumnCount}, Actions: {ActionCount}, Filters: {FilterCount}",
                    userDtos.Count, totalCount, columns.Count, actions.Count, filters.Count);

                return new PagedResponseDto<UserResponseDto>
                {
                    Items = userDtos,
                    Columns = columns,
                    Actions = actions,
                    Filters = filters,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "GetGridAsync | Error fetching user grid data.");

                throw;
            }
        }
        public async Task<bool> UserActivationAsync( int userId, string emailAddress, CancellationToken cancellationToken = default)
        {
            var user = await context.Users.FirstOrDefaultAsync(
                u => u.User_ID == userId && u.Email == emailAddress,
                cancellationToken);

            if (user == null)
                return false;

            if (user.Active == true)
                return true;

            user.Active = true;

            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "User activated successfully. UserId: {UserId}, Email: {Email}",
                userId,
                emailAddress);

            return true;
        }
        public Task<List<UserLookupDto>> GetManagersAsync(CancellationToken cancellationToken = default)
        {
            return context.Users
                .AsNoTracking()
                .Where(u => u.Active == true
                            && (u.Is_Manager == "Yes" || u.Role_Id == 504 || u.Role_Id == 505))
                .OrderBy(u => u.First_Name)
                .ThenBy(u => u.User_ID)
                .Select(u => new UserLookupDto
                {
                    UserId = u.User_ID,
                    FullName = u.First_Name + " " + u.Last_Name
                })
                .ToListAsync(cancellationToken);
        }
        public async Task<List<UserDropdownResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await context.Set<USERS_MASTERS>()
                .AsNoTracking()
                .Where(x => x.Active == true)
                .OrderBy(x => x.First_Name)
                .ThenBy(x => x.Last_Name)
                .Select(x => new UserDropdownResponseDto
                {
                    User_ID = x.User_ID,
                    Username = x.Username,
                    First_Name = x.First_Name,
                    Last_Name = x.Last_Name,
                    FullName = (
                        (x.First_Name ?? string.Empty) + " " +
                        (x.Last_Name ?? string.Empty)
                    ).Trim()
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<UserLookupDto>> GetUserLookupAsync(CancellationToken cancellationToken = default)
        {
            logger.LogDebug("STEP:[1] | GetUserLookup | Fetching active users.");

            var users = await context.Users
                .AsNoTracking()
                .Where(u => u.Active == true)
                .OrderBy(u => u.First_Name)
                .ThenBy(u => u.Last_Name)
                .Select(u => new UserLookupDto
                {
                    UserId = u.User_ID,
                    FullName = (
                        (u.First_Name ?? "") + " " +
                        (u.Last_Name ?? "")
                    ).Trim()
                })
                .ToListAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetUserLookup | Active users retrieved. Count: {Count}", users.Count);

            return users;
        }

    }
}
