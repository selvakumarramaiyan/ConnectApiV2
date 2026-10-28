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
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Encodings.Web;

namespace Connect.Application.Services
{
    public class UserService(IUserRepository userRepository, ILogger<UserService> logger,  IPhotoStorage photoStorage ,ITemplateRenderer templateRenderer, IUnitOfWork unitOfWork, IMapper mapper, IPasswordVerifier passwordVerifier, ICommunicationFactory communicationFactory, IOptions<ConnectSettings> connectSettings , IUnitOfWork unitOfWork1) : IUserService
    {
        public async Task<ServiceResultInfo<IEnumerable<UserResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var users = await userRepository.GetUsersAsync(cancellationToken);

            var userDtos = mapper.Map<List<UserResponseDto>>(users);
            return ServiceResultInfo<IEnumerable<UserResponseDto>>.SuccessResult("Users retrieved successfully.", userDtos, HttpStatusCode.OK);
        }
      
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

        public async Task<ServiceResultInfo<List<ActiveUserResponseDto>>> GetActiveUsersAsync( CancellationToken cancellationToken = default)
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

        public async Task<ServiceResultInfo<UserSavedDto>> CreateUserAsync(CreateUserRequestDto request, string? photoPath, int actorUserId, CancellationToken ct)
        {
            logger.LogInformation(
                "CreateUser started. Username: {Username}",
                request.Username);

            if (await userRepository.UsernameExistsAsync(
                    request.Username, ct))
            {
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    "Username already exists.",
                    HttpStatusCode.Conflict);
            }

            if (await userRepository.EmailExistsAsync(request.Email, null, ct))
            {
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    "Email already exists.",
                    HttpStatusCode.Conflict);
            }

            var user = mapper.Map<USERS_MASTERS>(request);

            user.Password = request.Password;
            user.Photo = photoPath;
            user.Notification_Email = "1";
            user.Createdby = actorUserId.ToString();
            user.Createddate = DateTime.UtcNow;

            await userRepository.SaveUserWithReportingManagerAsync(
                user,
                request.ReportingManagerId,
                isNew: true,
                ct);

            logger.LogInformation(
                "User created. UserId: {UserId}",
                user.User_ID);

            var emailSent = await SendWelcomeEmailAsync(user, request, ct);

            return ServiceResultInfo<UserSavedDto>.SuccessResult(
                "User created successfully.",
                new UserSavedDto
                {
                    UserId = user.User_ID,
                    WelcomeEmailSent = emailSent
                },
                HttpStatusCode.Created);
        }

        public async Task<ServiceResultInfo<UserSavedDto>> UpdateUserAsync(int userId,UpdateUserRequestDto request,string? photoPath,int actorUserId,CancellationToken ct)
        {
            if (userId <= 0)
            {
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    "Invalid user ID.",
                    HttpStatusCode.BadRequest);
            }

            if (userId == actorUserId && !request.IsActive)
            {
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    "You cannot deactivate your own account.",
                    HttpStatusCode.BadRequest);
            }

            var user = await userRepository.GetByIdAsync(userId, ct);

            if (user is null)
            {
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    "User not found.",
                    HttpStatusCode.NotFound);
            }

            if (await userRepository.EmailExistsAsync(
                    request.Email, userId, ct))
            {
                return ServiceResultInfo<UserSavedDto>.ErrorResult(
                    "Email already exists.",
                    HttpStatusCode.Conflict);
            }

            var managerChanged = user.Reporting_manager != (request.ReportingManagerId > 0 ? request.ReportingManagerId.ToString() : null);

            // Map request fields onto the existing entity.
            mapper.Map(request, user);

            if (photoPath is not null)
            {
                user.Photo = photoPath;
            }

            user.UpdatedBy = actorUserId.ToString();
            user.Updateddate = DateTime.UtcNow;

            await userRepository.SaveUserWithReportingManagerAsync(
                user,
                request.ReportingManagerId,
                isNew: false,
                ct);

            logger.LogInformation(
                "User updated. UserId: {UserId}",
                userId);

            return ServiceResultInfo<UserSavedDto>.SuccessResult(
                "User updated successfully.",
                new UserSavedDto { UserId = userId },
                HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<UserResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResultInfo<UserResponseDto>.ErrorResult("Invalid user ID.", HttpStatusCode.BadRequest);
            }

            var user = await userRepository.GetUserByValueAsync(id.ToString(), cancellationToken);

            if (user == null)
            {
                return ServiceResultInfo<UserResponseDto>.ErrorResult("User not found.", HttpStatusCode.NotFound);
            }

            var response = mapper.Map<UserResponseDto>(user);

            return ServiceResultInfo<UserResponseDto>.SuccessResult("User retrieved successfully.", response, HttpStatusCode.OK);
        }

        private async Task<bool> SendWelcomeEmailAsync( USERS_MASTERS user,CreateUserRequestDto request,CancellationToken ct)
        {
            if (user.Active != true ||
                string.IsNullOrWhiteSpace(user.Email))
            {
                return false;
            }

            try
            {
                var htmlBody = await BuildWelcomeEmailAsync(user, ct);

                await communicationFactory
                    .GetProvider(CommunicationChannel.Email)
                    .SendAsync(
                        new CommunicationMessage
                        {
                            Recipient = user.Email,
                            Subject = "Welcome to CogNet",
                            Body = htmlBody,
                            IsBodyHtml = true
                        },
                        ct);

                logger.LogInformation(
                    "Welcome email sent. UserId: {UserId}",
                    user.User_ID);

                return true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(
                    ex,
                    "Welcome email failed. UserId: {UserId}",
                    user.User_ID);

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

        public async Task<ServiceResultInfo<object>> DeleteUserAsync( int userId, CancellationToken cancellationToken = default)
        {
            var deleted = await userRepository.DeleteUserAsync(
                userId,
                cancellationToken);

            if (!deleted)
            {
                return ServiceResultInfo<object>.ErrorResult(
                    "User not found.",
                    HttpStatusCode.NotFound);
            }

            return ServiceResultInfo<object>.SuccessResult(
                "User deactivated successfully.",
                null,
                HttpStatusCode.OK);
        }

        public async Task<int> AssignClientAsync(int userId, UserClientAssignRequestDto request,int actorUserId,CancellationToken cancellationToken = default)
        {
            ValidateClientRequest(
                userId,
                actorUserId,
                request.ClientID,
                request.ClientAvailability);

            return await userRepository.AssignClientAsync(
                userId,
                request,
                actorUserId,
                cancellationToken);
        }

        public async Task<int> UpdateClientAsync( int userId, UserClientUpdateRequestDto request, int actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateClientRequest(
                userId,
                actorUserId,
                request.ClientID,
                request.ClientAvailability);

            return await userRepository.UpdateClientAsync(
                userId,
                request,
                actorUserId,
                cancellationToken);
        }

        private static void ValidateClientRequest( int userId, int actorUserId, string clientId, List<UserClientAvailabilityDto>? availability)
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


        public async Task<ServiceResultInfo<object>> AssignAsync(AssignProcessRequestDto request, int createdBy)
        {
            var processes = request.Processes;
            if (processes.Count == 0)
                return ServiceResultInfo<object>.ErrorResult("Please select at least one process.");

            if (await userRepository.ExistsAsync(request.UserId.ToString(), request.ClientId))
                return ServiceResultInfo<object>.ErrorResult(
                    "An assignment already exists for this user and client. Use update instead.");

            var empId = await userRepository.GetUserByValueAsync(request.UserId.ToString());
            if (empId is null)
                return ServiceResultInfo<object>.ErrorResult("Employee not found for the given user.");

            var entity = mapper.Map<UserProcessAssignment>(request);
            entity.EmpID = empId.Username;

            await userRepository.AddAsync(entity);
            await unitOfWork.SaveChangesAsync();

            return ServiceResultInfo<object>.SuccessResult( "Processes assigned successfully!" , null);
        }

        public async Task<ServiceResultInfo<object>> UpdateAsync( UpdateProcessRequestDto request, int updatedBy)
        {
           
            if (request.Processes.Count == 0)
                return ServiceResultInfo<object>.ErrorResult("Please select at least one process.");

            var entity = await userRepository.GetActiveAsync(request.UserId, request.ClientId);
            if (entity is null)
                return ServiceResultInfo<object>.ErrorResult("No existing assignment found to update.");

            entity.ProcessAssigned = string.Join(",", request.Processes);
            entity.UpdatedDate = DateTime.Now;
            entity.UpdatedBy = updatedBy.ToString();

             userRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();


            return ServiceResultInfo<object>.SuccessResult("Processes updated successfully!", null);
        }

    }
}
