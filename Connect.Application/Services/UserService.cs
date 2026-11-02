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
using System.Text.Encodings.Web;

namespace Connect.Application.Services
{
    public class UserService(IUserRepository userRepository, ILogger<UserService> logger, IPhotoStorage photoStorage, ITemplateRenderer templateRenderer, IUnitOfWork unitOfWork, IMapper mapper,  ICommunicationFactory communicationFactory, IOptions<ConnectSettings> connectSettings ) : IUserService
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

        public async Task<ServiceResultInfo<List<ActiveUserResponseDto>>> GetActiveUsersAsync(CancellationToken cancellationToken = default)
        {
            // Execute repository
            var dataTable = await userRepository.GetActiveUsersAsync(cancellationToken);

            // Convert DataTable into DTO list
            var users = ServiceExecutionHelper.ConvertToList<ActiveUserResponseDto>(dataTable);

            logger.LogInformation("Active users retrieved successfully. Count: {Count}",
                users.Count);

            // Return standardized response
            return ServiceResultInfo<List<ActiveUserResponseDto>>.SuccessResult(
                    "Active users retrieved successfully.", users);
        }

        //New Code------------------------------------------
        //public async Task<ServiceResultInfo<UserSavedDto>> CreateUserAsync( CreateUserRequestDto request, IFormFile? photo, int actorUserId, CancellationToken ct)
        //{
        //    logger.LogInformation(
        //        "STEP:[1] | CreateUser | Request received. Username: {Username}, ActorUserId: {ActorUserId}, HasPhoto: {HasPhoto}",
        //        request.Username, actorUserId, photo is not null);

        //    // 2. Username uniqueness.
        //    if (await userRepository.UsernameExistsAsync(request.Username, ct))
        //    {
        //        logger.LogWarning("STEP:[2] | CreateUser | Username already exists. Username: {Username}", request.Username);
        //        return ServiceResultInfo<UserSavedDto>.ErrorResult("Username already exists.", HttpStatusCode.Conflict);
        //    }
        //    logger.LogInformation("STEP:[2] | CreateUser | Username is available. Username: {Username}", request.Username);

        //    // 3. Email uniqueness.
        //    if (await userRepository.EmailExistsAsync(request.Email, null, ct))
        //    {
        //        logger.LogWarning("STEP:[3] | CreateUser | Email already exists. Username: {Username}", request.Username);
        //        return ServiceResultInfo<UserSavedDto>.ErrorResult("Email already exists.", HttpStatusCode.Conflict);
        //    }
        //    logger.LogInformation("STEP:[3] | CreateUser | Email is available. Username: {Username}", request.Username);

        //    // 4. Save photo (only after validation passed, so rejected requests leave no file behind).
        //    var (photoPath, photoError) = await SavePhotoAsync(photo, ct);
        //    if (photoError is not null)
        //    {
        //        logger.LogWarning("STEP:[4] | CreateUser | Photo rejected. Username: {Username}, Reason: {Reason}",
        //            request.Username, photoError);
        //        return ServiceResultInfo<UserSavedDto>.ErrorResult(photoError, HttpStatusCode.BadRequest);
        //    }
        //    logger.LogInformation("STEP:[4] | CreateUser | Photo step completed. Username: {Username}, HasPhoto: {HasPhoto}",
        //        request.Username, photoPath is not null);

        //    // 5. Map and persist. Remove the new photo if persistence fails.
        //    USERS_MASTERS user;
        //    try
        //    {
        //        user = mapper.Map<USERS_MASTERS>(request);
        //        user.Password = request.Password;
        //        user.Photo = photoPath;
        //        user.Notification_Email = "1";
        //        user.Createdby = actorUserId.ToString();
        //        user.Createddate = DateTime.UtcNow;

        //        await userRepository.SaveUserWithReportingManagerAsync(user, request.ReportingManagerId, isNew: true, ct);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError(ex, "STEP:[5] | CreateUser | Save failed, rolling back photo. Username: {Username}",
        //            request.Username);
        //        DeletePhotoSafely(photoPath);
        //        throw;
        //    }
        //    logger.LogInformation(
        //        "STEP:[5] | CreateUser | User saved. UserId: {UserId}, ReportingManagerId: {ReportingManagerId}",
        //        user.User_ID, request.ReportingManagerId);

        //    // 6. Welcome email (failure here must NOT delete the photo; the user already exists).
        //    var emailSent = await SendWelcomeEmailAsync(user, request, ct);
        //    logger.LogInformation(
        //        "STEP:[6] | CreateUser | Welcome email processed. UserId: {UserId}, EmailSent: {EmailSent}",
        //        user.User_ID, emailSent);

        //    // 7. Return success.
        //    logger.LogInformation("STEP:[7] | CreateUser | User created successfully. UserId: {UserId}", user.User_ID);

        //    return ServiceResultInfo<UserSavedDto>.SuccessResult(
        //        "User created successfully.",
        //        new UserSavedDto { UserId = user.User_ID, WelcomeEmailSent = emailSent },
        //        HttpStatusCode.Created);
        //}

        //public async Task<ServiceResultInfo<UserSavedDto>> UpdateUserAsync( int userId, UpdateUserRequestDto request, IFormFile? photo, int actorUserId, CancellationToken ct)
        //{
        //    logger.LogInformation(
        //        "STEP:[1] | UpdateUser | Request received. UserId: {UserId}, ActorUserId: {ActorUserId}, HasPhoto: {HasPhoto}",
        //        userId, actorUserId, photo is not null);

        //    // 2. Validate ID.
        //    if (userId <= 0)
        //    {
        //        logger.LogWarning("STEP:[2] | UpdateUser | Invalid user ID. UserId: {UserId}", userId);
        //        return ServiceResultInfo<UserSavedDto>.ErrorResult("Invalid user ID.", HttpStatusCode.BadRequest);
        //    }

        //    // 3. Self-deactivation guard.
        //    if (userId == actorUserId && !request.IsActive)
        //    {
        //        logger.LogWarning("STEP:[3] | UpdateUser | Self-deactivation blocked. UserId: {UserId}", userId);
        //        return ServiceResultInfo<UserSavedDto>.ErrorResult(
        //            "You cannot deactivate your own account.", HttpStatusCode.BadRequest);
        //    }

        //    // 4. Load user.
        //    var user = await userRepository.GetUserByValueAsync(userId.ToString(), ct);
        //    if (user is null)
        //    {
        //        logger.LogWarning("STEP:[4] | UpdateUser | User not found. UserId: {UserId}", userId);
        //        return ServiceResultInfo<UserSavedDto>.ErrorResult("User not found.", HttpStatusCode.NotFound);
        //    }
        //    logger.LogInformation("STEP:[4] | UpdateUser | User found. UserId: {UserId}", userId);

        //    // 5. Email uniqueness (excluding self).
        //    if (await userRepository.EmailExistsAsync(request.Email, userId, ct))
        //    {
        //        logger.LogWarning("STEP:[5] | UpdateUser | Email already exists. UserId: {UserId}", userId);
        //        return ServiceResultInfo<UserSavedDto>.ErrorResult("Email already exists.", HttpStatusCode.Conflict);
        //    }
        //    logger.LogInformation("STEP:[5] | UpdateUser | Email check passed. UserId: {UserId}", userId);

        //    // 6. Save new photo (if any), after all validation passed.
        //    var (newPhotoPath, photoError) = await SavePhotoAsync(photo, ct);
        //    if (photoError is not null)
        //    {
        //        logger.LogWarning("STEP:[6] | UpdateUser | Photo rejected. UserId: {UserId}, Reason: {Reason}",
        //            userId, photoError);
        //        return ServiceResultInfo<UserSavedDto>.ErrorResult(photoError, HttpStatusCode.BadRequest);
        //    }
        //    logger.LogInformation("STEP:[6] | UpdateUser | Photo step completed. UserId: {UserId}, PhotoReplaced: {PhotoReplaced}",
        //        userId, newPhotoPath is not null);

        //    // 7. Map and persist. Remove the new photo if persistence fails.
        //    var oldPhotoPath = user.Photo;
        //    var managerChanged = user.Reporting_manager !=
        //        (request.ReportingManagerId > 0 ? request.ReportingManagerId.ToString() : null);

        //    try
        //    {
        //        mapper.Map(request, user);

        //        if (newPhotoPath is not null)
        //            user.Photo = newPhotoPath;

        //        user.UpdatedBy = actorUserId.ToString();
        //        user.Updateddate = DateTime.UtcNow;

        //        await userRepository.SaveUserWithReportingManagerAsync(user, request.ReportingManagerId, isNew: false, ct);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError(ex, "STEP:[7] | UpdateUser | Save failed, rolling back photo. UserId: {UserId}", userId);
        //        DeletePhotoSafely(newPhotoPath);
        //        throw;
        //    }
        //    logger.LogInformation(
        //        "STEP:[7] | UpdateUser | User saved. UserId: {UserId}, ManagerChanged: {ManagerChanged}",
        //        userId, managerChanged);

        //    // 8. Remove the old photo file now that the DB points to the new one.
        //    if (newPhotoPath is not null && !string.IsNullOrWhiteSpace(oldPhotoPath) && oldPhotoPath != newPhotoPath)
        //    {
        //        DeletePhotoSafely(oldPhotoPath);
        //        logger.LogInformation("STEP:[8] | UpdateUser | Old photo removed. UserId: {UserId}", userId);
        //    }

        //    // 9. Return success.
        //    logger.LogInformation("STEP:[9] | UpdateUser | User updated successfully. UserId: {UserId}", userId);

        //    return ServiceResultInfo<UserSavedDto>.SuccessResult(
        //        "User updated successfully.", new UserSavedDto { UserId = userId }, HttpStatusCode.OK);
        //}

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

            // 4. Self-deactivation guard.
            if (!isNew && userId == actorUserId)
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    "You cannot deactivate your own account.", HttpStatusCode.BadRequest);

            // 5. Load existing user.
            USERS_MASTERS? user = null;

            if (!isNew)
            {
                user = await userRepository.GetUserByValueAsync(
                    userId.ToString(), ct);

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

                    user.Password = createRequest.Password;
                    user.Photo = photoPath;
                    user.Notification_Email = "1";
                    user.Active = true;
                    user.Createdby = actorUserId.ToString();
                    user.Createddate = DateTime.UtcNow;
                }
                else
                {
                    mapper.Map(request, user!);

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

        public async Task<ServiceResultInfo<PagedResponseDto<UserResponseDto>>> GetAllAsync(int page = 1, int pageSize = 10, string? search = null, string? sortBy = null, string? sortDirection = "asc", CancellationToken cancellationToken = default)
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

            var (users, totalCount) = await userRepository.GetUsersAsync(
                page,
                pageSize,
                search,
                sortBy,
                sortDirection,
                cancellationToken);

            logger.LogInformation(
                "STEP:[4] | GetAllUsers | Users retrieved. TotalCount: {TotalCount}, Page: {Page}",
                totalCount, page);

            var userDtos = mapper.Map<List<UserResponseDto>>(users);

            var response = new PagedResponseDto<UserResponseDto>
            {
                Items = userDtos,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            logger.LogInformation(
                "STEP:[5] | GetAllUsers | Response prepared successfully. ReturnedCount: {ReturnedCount}, TotalPages: {TotalPages}",
                userDtos.Count, response.TotalPages);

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



        //Helper Methods 
        
        private async Task<bool> SendWelcomeEmailAsync(USERS_MASTERS user, CreateUserRequestDto request, CancellationToken ct)
        {
            if (user.Active != true || string.IsNullOrWhiteSpace(user.Email))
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

            var values = new Dictionary<string, string?>
            {
                ["UserName"] = string.IsNullOrWhiteSpace(fullName)
                    ? "User"
                    : fullName,

                ["UserId"] = user.Username ?? string.Empty,

                ["ConnectUrl"] = connectSettings.Value.LoginUrl,

                ["LearnHubUrl"] = connectSettings.Value.LearnHubUrl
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

        
    }
}
