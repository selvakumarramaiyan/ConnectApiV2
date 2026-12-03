using AutoMapper;
using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.Common.Settings;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Connect.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;

namespace Connect.Application.Services
{
    public class UserService(IUserRepository userRepository, ILogger<UserService> logger, IPhotoStorage photoStorage, ITemplateRenderer templateRenderer, IUnitOfWork unitOfWork, IMapper mapper,  ICommunicationFactory communicationFactory, IOptions<ConnectSettings> connectSettings) : IUserService
    {
     
        public async Task<ServiceResultInfo<UserTimeSpendDetailsResponseDto>> GetUserTimeSpendAsync(int userId, CancellationToken cancellationToken = default)
        {
            // Validate input
            if (userId <= 0)
            {
                logger.LogWarning("Invalid UserId: {UserId}", userId);
                return ServiceResultInfo<UserTimeSpendDetailsResponseDto>.ErrorResult("Invalid UserId.", HttpStatusCode.BadRequest);
            }

            // Repository returns DataSet
            var dataSet = await userRepository.GetUserTimeSpendAsync(userId, cancellationToken);

            // Convert DataSet tables into DTO lists
            var users = ServiceExecutionHelper.ConvertToList<UserMasterResponseDto>(dataSet.Tables[0]);
            var timeSpend = ServiceExecutionHelper.ConvertToList<UserTimeSpendResponseDto>(dataSet.Tables[1]);

            // User not found
            if (users.Count == 0)
            {
                logger.LogWarning("User not found. UserId: {UserId}", userId);
                return ServiceResultInfo<UserTimeSpendDetailsResponseDto>.ErrorResult("User not found.", HttpStatusCode.NotFound);
            }

            // Prepare response
            var response = new UserTimeSpendDetailsResponseDto
            {
                User = users[0],
                TimeSpend = timeSpend
            };

            logger.LogInformation("User time spend retrieved successfully. UserId: {UserId}, TimeSpendRecords: {Count}",
                userId, timeSpend.Count);

            return ServiceResultInfo<UserTimeSpendDetailsResponseDto>.SuccessResult("User time spend details retrieved successfully.", response);
        }

        //New Code------------------------------------------
        public async Task<ServiceResultInfo<UserSavedDto>> SaveUserAsync( int userId, UserSaveRequestDtoBase request, IFormFile? photo,  int actorUserId,  CancellationToken ct)
        {
            bool isNew = userId == 0;
            string operation = isNew ? "CreateUser" : "UpdateUser";

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. UserId: {UserId}, ActorUserId: {ActorUserId}",
                operation, userId, actorUserId);

            // 2. Validate ID.
            if (userId < 0)
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    "Invalid user ID.", HttpStatusCode.BadRequest);

            // 3. Create-specific validation.
            if (isNew)
            {
                if (request is not CreateUserRequestDto createRequest)
                    return ServiceResultInfo<UserSavedDto>.ErrorResult(
                        "Username and password are required for user creation.",
                        HttpStatusCode.BadRequest);

                if (await userRepository.UsernameExistsAsync(createRequest.Username, ct))
                    return ServiceResultInfo<UserSavedDto>.ErrorResult(
                        "Username already exists.", HttpStatusCode.Conflict);
            }

            //// 4. Self-deactivation guard.
            //if (!isNew && userId == actorUserId)
            //    return ServiceResultInfo<UserSavedDto>.ErrorResult(
            //        "You cannot deactivate your own account.", HttpStatusCode.BadRequest);

            // 5. Load existing user.
            USERS_MASTERS? user = null;

            if (!isNew)
            {
                user = await userRepository.GetUserByIdAsync(
                    userId, ct);

                if (user is null)
                    return ServiceResultInfo<UserSavedDto>.ErrorResult(
                        "User not found.", HttpStatusCode.NotFound);
            }

            // 6. Email uniqueness.
            if (await userRepository.EmailExistsAsync(
                request.Email, isNew ? null : userId, ct))
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    "Email already exists.", HttpStatusCode.Conflict);

            // 7. Save photo.
            var (photoPath, photoError) = await SavePhotoAsync(photo, ct);

            if (photoError is not null)
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    photoError, HttpStatusCode.BadRequest);

            string? oldPhotoPath = user?.Photo;

            bool managerChanged = !isNew &&
                user!.Reporting_manager !=
                (request.ReportingManagerId > 0
                    ? request.ReportingManagerId.ToString()
                    : null);

            // 8. Map and persist.
            try
            {
                if (isNew)
                {
                    var createRequest = (CreateUserRequestDto)request;

                    user = mapper.Map<USERS_MASTERS>(createRequest);

                   // user.Password = createRequest.Password;
                    user.Photo = photoPath;
                    user.Notification_Email = "1";
                    user.Active = false;
                    user.Createdby = actorUserId.ToString();
                    user.Createddate = DateTime.UtcNow;
                }
                else
                {
                    var updateRequest = (UpdateUserRequestDto)request;

                    //user = mapper.Map<USERS_MASTERS>(updateRequest);
                    mapper.Map(updateRequest, user!);

                    if (photoPath is not null)
                        user!.Photo = photoPath;

                    user!.UpdatedBy = actorUserId.ToString();
                    user.Updateddate = DateTime.UtcNow;
                }

                await userRepository.SaveUserWithReportingManagerAsync(
                    user!,
                    request.ReportingManagerId,
                    isNew,
                    ct);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "STEP:[8] | {Operation} | Save failed. Rolling back photo.",
                    operation);

                DeletePhotoSafely(photoPath);
                throw;
            }

            int savedUserId = user!.User_ID;

            logger.LogInformation(
                "STEP:[8] | {Operation} | User saved. UserId: {UserId}, ManagerChanged: {ManagerChanged}",
                operation, savedUserId, managerChanged);

            // 9. Remove old photo after successful update.
            if (!isNew &&
                photoPath is not null &&
                !string.IsNullOrWhiteSpace(oldPhotoPath) &&
                oldPhotoPath != photoPath)
            {
                DeletePhotoSafely(oldPhotoPath);
            }

            // 10. Welcome email (Create only).
            bool emailSent = false;

            if (isNew)
            {
                emailSent = await SendWelcomeEmailAsync(
                    user,
                    (CreateUserRequestDto)request,
                    ct);
            }

            // 11. Return response.
            return ServiceResultInfo<UserSavedDto>.SuccessResult(
                isNew ? "User created successfully." : "User updated successfully.",
                new UserSavedDto
                {
                    UserId = savedUserId,
                    WelcomeEmailSent = emailSent
                },
                isNew ? HttpStatusCode.Created : HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<UserResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetUserById | Request received. UserId: {UserId}", id);

            if (id <= 0)
            {
                logger.LogWarning("STEP:[2] | GetUserById | Invalid user ID. UserId: {UserId}", id);
                return ServiceResultInfo<UserResponseDto>.ErrorResult("Invalid user ID.", HttpStatusCode.BadRequest);
            }

            var user = await userRepository.GetUserByValueAsync(id.ToString(), cancellationToken);
            if (user == null)
            {
                logger.LogWarning("STEP:[3] | GetUserById | User not found. UserId: {UserId}", id);
                return ServiceResultInfo<UserResponseDto>.ErrorResult("User not found.", HttpStatusCode.NotFound);
            }
            logger.LogInformation("STEP:[3] | GetUserById | User found. UserId: {UserId}", id);

            var response = mapper.Map<UserResponseDto>(user);
            logger.LogInformation("STEP:[4] | GetUserById | User retrieved successfully. UserId: {UserId}", id);

            return ServiceResultInfo<UserResponseDto>.SuccessResult("User retrieved successfully.", response, HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<bool>> DeleteUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteUser | Request received. UserId: {UserId}", userId);

            var deleted = await userRepository.DeleteUserAsync(userId, cancellationToken);
            if (!deleted)
            {
                logger.LogWarning("STEP:[2] | DeleteUser | User not found. UserId: {UserId}", userId);
                return ServiceResultInfo<bool>.ErrorResult("User not found.", HttpStatusCode.NotFound);
            }

            logger.LogInformation("STEP:[2] | DeleteUser | User deactivated successfully. UserId: {UserId}", userId);
            return ServiceResultInfo <bool>.SuccessResult("User deactivated successfully.", true, HttpStatusCode.OK);
        }
        public async Task<int> AssignClientAsync(int userId, UserClientAssignRequestDto request, int actorUserId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | AssignClient | Request received. UserId: {UserId}, ClientId: {ClientId}, ActorUserId: {ActorUserId}",
                userId, request.ClientID, actorUserId);

            ValidateClientRequest(userId, actorUserId, request.ClientID, request.ClientAvailability);
            logger.LogInformation("STEP:[2] | AssignClient | Validation passed. UserId: {UserId}", userId);

            var result = await userRepository.AssignClientAsync(userId, request, actorUserId, cancellationToken);
            logger.LogInformation(
                "STEP:[3] | AssignClient | Client assigned. UserId: {UserId}, ClientId: {ClientId}, Result: {Result}",
                userId, request.ClientID, result);

            return result;
        }
        public async Task<int> UpdateClientAsync(int userId, UserClientUpdateRequestDto request, int actorUserId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | UpdateClient | Request received. UserId: {UserId}, ClientId: {ClientId}, ActorUserId: {ActorUserId}",
                userId, request.ClientID, actorUserId);

            ValidateClientRequest(userId, actorUserId, request.ClientID, request.ClientAvailability);
            logger.LogInformation("STEP:[2] | UpdateClient | Validation passed. UserId: {UserId}", userId);

            var result = await userRepository.UpdateClientAsync(userId, request, actorUserId, cancellationToken);
            logger.LogInformation(
                "STEP:[3] | UpdateClient | Client updated. UserId: {UserId}, ClientId: {ClientId}, Result: {Result}",
                userId, request.ClientID, result);

            return result;
        }
        public async Task<ServiceResultInfo<PagedResponseDto<UserResponseDto>>> GetGridAsync(int page = 1, int pageSize = 10, string? search = null, string? sortBy = null, string? sortDirection = "asc", bool? Active =true, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetAllUsers | Request received. Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                page, pageSize, search, sortBy, sortDirection);

            if (page < 1)
            {
                logger.LogWarning(
                    "STEP:[2] | GetAllUsers | Invalid page number. Page: {Page}",
                    page);

                return ServiceResultInfo<PagedResponseDto<UserResponseDto>>
                    .ErrorResult(
                        "Page must be greater than zero.",
                        HttpStatusCode.BadRequest);
            }

            if (pageSize < 1 || pageSize > 100)
            {
                logger.LogWarning(
                    "STEP:[2] | GetAllUsers | Invalid page size. PageSize: {PageSize}",
                    pageSize);

                return ServiceResultInfo<PagedResponseDto<UserResponseDto>>
                    .ErrorResult(
                        "Page size must be between 1 and 100.",
                        HttpStatusCode.BadRequest);
            }

            if (!string.IsNullOrWhiteSpace(sortDirection) &&
                !sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
                !sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
            {
                logger.LogWarning(
                    "STEP:[2] | GetAllUsers | Invalid sort direction. SortDirection: {SortDirection}",
                    sortDirection);

                return ServiceResultInfo<PagedResponseDto<UserResponseDto>>
                    .ErrorResult(
                        "Sort direction must be 'asc' or 'desc'.",
                        HttpStatusCode.BadRequest);
            }

            logger.LogInformation(
                "STEP:[3] | GetAllUsers | Fetching users from repository.");

            var response = await userRepository.GetGridAsync(
                page,
                pageSize,
                search,
                sortBy,
                sortDirection, Active,
                cancellationToken);

            logger.LogInformation(
                "STEP:[4] | GetAllUsers | Users retrieved. TotalCount: {TotalCount}, Page: {Page}",
                response.TotalCount, page);

          

            logger.LogInformation(
                "STEP:[5] | GetAllUsers | Response prepared successfully. ReturnedCount: {ReturnedCount}, TotalPages: {TotalPages}",
                response.Items.Count(), response.TotalPages);

            return ServiceResultInfo<PagedResponseDto<UserResponseDto>>
                .SuccessResult(
                    "Users retrieved successfully.",
                    response,
                    HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<bool>> AssignAsync(AssignProcessRequestDto request, int createdBy)
        {
            logger.LogInformation(
                "STEP:[1] | AssignProcess | Request received. UserId: {UserId}, ClientId: {ClientId}, ProcessCount: {Count}, CreatedBy: {CreatedBy}",
                request.UserId, request.ClientId, request.Processes.Count, createdBy);

            var processes = request.Processes;
            if (processes.Count == 0)
            {
                logger.LogWarning("STEP:[2] | AssignProcess | No process selected. UserId: {UserId}", request.UserId);
                return ServiceResultInfo<bool>.ErrorResult("Please select at least one process.");
            }

            if (await userRepository.UserProcessExistsAsync(request.UserId.ToString(), request.ClientId))
            {
                logger.LogWarning(
                    "STEP:[3] | AssignProcess | Assignment already exists. UserId: {UserId}, ClientId: {ClientId}",
                    request.UserId, request.ClientId);
                return ServiceResultInfo<bool>.ErrorResult(
                    "An assignment already exists for this user and client. Use update instead.");
            }
            logger.LogInformation("STEP:[3] | AssignProcess | No existing assignment. UserId: {UserId}", request.UserId);

            var empId = await userRepository.GetUserByValueAsync(request.UserId.ToString());
            if (empId is null)
            {
                logger.LogWarning("STEP:[4] | AssignProcess | Employee not found. UserId: {UserId}", request.UserId);
                return ServiceResultInfo<bool>.ErrorResult("Employee not found for the given user.");
            }
            logger.LogInformation("STEP:[4] | AssignProcess | Employee found. UserId: {UserId}", request.UserId);

            var entity = mapper.Map<UserProcessAssignment>(request);
            entity.EmpID = empId.Username ?? string.Empty;

            await userRepository.UserProcessAddAsync(entity);
            await unitOfWork.SaveChangesAsync();
            logger.LogInformation(
                "STEP:[5] | AssignProcess | Processes assigned. UserId: {UserId}, ClientId: {ClientId}",
                request.UserId, request.ClientId);

            return ServiceResultInfo<bool>.SuccessResult("Processes assigned successfully!", true ,HttpStatusCode.Created);
        }
        public async Task<ServiceResultInfo<bool>> UpdateAsync(UpdateProcessRequestDto request, int updatedBy)
        {
            logger.LogInformation(
                "STEP:[1] | UpdateProcess | Request received. UserId: {UserId}, ClientId: {ClientId}, ProcessCount: {Count}, UpdatedBy: {UpdatedBy}",
                request.UserId, request.ClientId, request.Processes.Count, updatedBy);

            if (request.Processes.Count == 0)
            {
                logger.LogWarning("STEP:[2] | UpdateProcess | No process selected. UserId: {UserId}", request.UserId);
                return ServiceResultInfo<bool>.ErrorResult("Please select at least one process.");
            }

            var entity = await userRepository.GetActiveAsync(request.UserId, request.ClientId);
            if (entity is null)
            {
                logger.LogWarning(
                    "STEP:[3] | UpdateProcess | No existing assignment. UserId: {UserId}, ClientId: {ClientId}",
                    request.UserId, request.ClientId);
                return ServiceResultInfo<bool>.ErrorResult("No existing assignment found to update.");
            }
            logger.LogInformation("STEP:[3] | UpdateProcess | Assignment found. UserId: {UserId}", request.UserId);

            entity.ProcessAssigned = string.Join(",", request.Processes);
            entity.UpdatedDate = DateTime.Now;
            entity.UpdatedBy = updatedBy.ToString();

            userRepository.UserProcessUpdate(entity);
            await unitOfWork.SaveChangesAsync();
            logger.LogInformation(
                "STEP:[4] | UpdateProcess | Processes updated. UserId: {UserId}, ClientId: {ClientId}",
                request.UserId, request.ClientId);

            return ServiceResultInfo<bool>.SuccessResult("Processes updated successfully!", true, HttpStatusCode.NoContent);
        }
        public async Task<ServiceResultInfo<List<UserLookupDto>>> GetManagersAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetManagers | Fetching managers from repository.");

            var managers = await userRepository.GetManagersAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetManagers | Managers retrieved. Count: {Count}", managers.Count);

            return ServiceResultInfo<List<UserLookupDto>>
                .SuccessResult("Managers retrieved successfully.", managers, HttpStatusCode.OK);
        }
        public async Task<UserPhotoDto?> GetUserPhotoAsync( int userId, CancellationToken ct)
        {
            logger.LogInformation(
                "GetUserPhoto | Request received. UserId: {UserId}",
                userId);

            if (userId <= 0)
                return null;

            var user = await userRepository.GetUserByIdAsync(userId, ct);

            if (user is null || string.IsNullOrWhiteSpace(user.Photo))
                return null;

            var (content, contentType) = await photoStorage.GetAsync(user.Photo, ct);

            if (content is null)
                return null;

            return new UserPhotoDto
            {
                Content = content,
                ContentType = contentType,
                First_Name = user.First_Name,
                Last_Name = user.Last_Name,
                Title = user.Title,
                Email = user.Email
            };
        }
        public async Task<ServiceResultInfo<List<UserDropdownResponseDto>>> GetAllAsync( CancellationToken ct = default)
        {
            const string operation = nameof(GetAllAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received.",
                operation);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async token =>
                {
                    logger.LogInformation(
                        "STEP:[2] | {Operation} | Fetching user lookup records.",
                        operation);

                    var users = await userRepository.GetAllAsync(token);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Records retrieved. Count: {Count}",
                        operation,
                        users.Count);

                    return users;
                },
                resultHandler: data =>
                    ServiceResultInfo<List<UserDropdownResponseDto>>.SuccessResult(
                        "User records retrieved successfully.",
                        data,
                        HttpStatusCode.OK),
                logger: logger,
                operationName: operation,
                cancellationToken: ct);
        }
        //Helper Methods         
        private async Task<bool> SendWelcomeEmailAsync(USERS_MASTERS user, CreateUserRequestDto request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                logger.LogWarning(
                    "STEP:[1] | WelcomeEmail | Skipped, user not eligible. UserId: {UserId}, Active: {Active}, HasEmail: {HasEmail}",
                    user.User_ID, user.Active, !string.IsNullOrWhiteSpace(user.Email));
                return false;
            }

            try
            {
                logger.LogInformation("STEP:[2] | WelcomeEmail | Building template. UserId: {UserId}", user.User_ID);
                var htmlBody = await BuildWelcomeEmailAsync(user, ct);

                await communicationFactory
                    .GetProvider(CommunicationChannel.Email)
                    .SendAsync(new CommunicationMessage
                    {
                        Recipient = user.Email,
                        Subject = "Welcome to CogNet",
                        Body = htmlBody,
                        IsBodyHtml = true
                    }, ct);

                logger.LogInformation("STEP:[3] | WelcomeEmail | Email sent. UserId: {UserId}", user.User_ID);
                return true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "STEP:[3] | WelcomeEmail | Email failed. UserId: {UserId}", user.User_ID);
                return false;
            }
        }
        private async Task<string> BuildWelcomeEmailAsync(USERS_MASTERS user, CancellationToken ct)
        {
            var fullName = $"{user.First_Name} {user.Last_Name}".Trim();
            // Encrypt User ID
            var encryptedUserId = 
                user.User_ID.ToString();

            // Build Activation URL
            var baseUrl = connectSettings.Value.LoginUrl.TrimEnd('/');

            var activationUrl =
                $"{baseUrl}/set-password" +
                $"?emailAddress={Uri.EscapeDataString(user.Email ?? string.Empty)}" +
                $"&userId={Uri.EscapeDataString(encryptedUserId)}";

            var values = new Dictionary<string, string?>
            {
                ["UserName"] = string.IsNullOrWhiteSpace(fullName)
                    ? "User"
                    : fullName,
                ["UserId"] = user.Username ?? string.Empty,
                ["ConnectUrl"] = connectSettings.Value.LoginUrl,
                ["LearnHubUrl"] = connectSettings.Value.LearnHubUrl ,
                ["ActivationUrl"] = activationUrl
            };

            return await templateRenderer.RenderAsync(
                "WelcomeUser.html",
                values,
                ct);
        }
        private static void ValidateClientRequest(int userId, int actorUserId, string clientId, List<UserClientAvailabilityDto>? availability)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            //if (actorUserId <= 0)
            //    throw new ArgumentException("Invalid actor user ID.");

            if (string.IsNullOrWhiteSpace(clientId))
                throw new ArgumentException("ClientID is required.");

            if (availability is null)
                throw new ArgumentException("ClientAvailability is required.");

            if (availability.Any(x => string.IsNullOrWhiteSpace(x.ClientID)))
                throw new ArgumentException(
                    "Every availability item must contain a ClientID.");
        }

        // ---------- Photo helpers ----------

        private async Task<(string? Path, string? Error)> SavePhotoAsync(IFormFile? photo, CancellationToken ct)
        {
            if (photo is null)
                return (null, null);

            var (path, error) = await photoStorage.SaveAsync(photo, ct);
            return error is null ? (path, null) : (null, error);
        }
        private void DeletePhotoSafely(string? photoPath)
        {
            if (string.IsNullOrWhiteSpace(photoPath))
                return;

            try
            {
                photoStorage.Delete(photoPath);
            }
            catch (Exception ex)
            {
                // Cleanup must never mask the original exception.
                logger.LogError(ex, "Photo cleanup failed. PhotoPath: {PhotoPath}", photoPath);
            }
        }

        public async Task<ServiceResultInfo<List<UserLookupDto>>> GetUserLookupAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetUserLookup | Request received.");

            var users = await userRepository.GetUserLookupAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetUserLookup | Users retrieved successfully. Count: {Count}", users.Count);

            return ServiceResultInfo<List<UserLookupDto>>.SuccessResult("Users retrieved successfully.", users, HttpStatusCode.OK);
        }

    }
}
