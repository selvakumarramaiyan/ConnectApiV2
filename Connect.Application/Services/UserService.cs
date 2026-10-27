using AutoMapper;
using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Connect.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services
{
    public class UserService(IUserRepository userRepository, ILogger<UserService> logger,
        IUnitOfWork unitOfWork, IMapper mapper, IPasswordVerifier passwordVerifier) : IUserService
    {
        public async Task<ServiceResultInfo<IEnumerable<UserResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var users = await userRepository.GetUsersAsync(cancellationToken);

            var userDtos = mapper.Map<List<UserResponseDto>>(users);
            return ServiceResultInfo<IEnumerable<UserResponseDto>>.SuccessResult("Users retrieved successfully.", userDtos, HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<UserResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return ServiceResultInfo<UserResponseDto>.ErrorResult("Invalid user ID.", HttpStatusCode.BadRequest);
            }

            var user = await userRepository.GetByIdAsync(id, cancellationToken);

            if (user == null)
            {
                return ServiceResultInfo<UserResponseDto>.ErrorResult("User not found.", HttpStatusCode.NotFound);
            }

            var response = mapper.Map<UserResponseDto>(user);

            return ServiceResultInfo<UserResponseDto>.SuccessResult("User retrieved successfully.", response, HttpStatusCode.OK);
        }
        public async Task<ServiceResultInfo<int>> SaveAsync(UserSaveRequestDto request, CancellationToken cancellationToken = default)
        {
            if (request.UserId < 0)
            {
                return ServiceResultInfo<int>.ErrorResult("Invalid user ID.",
                    HttpStatusCode.BadRequest);
            }

            bool isNewUser = request.UserId == 0 ;
            USERS_MASTERS user;

            if (isNewUser)
            {
                if (string.IsNullOrWhiteSpace(request.Password))
                {
                    return ServiceResultInfo<int>.ErrorResult("Password is required.", HttpStatusCode.BadRequest);
                }

                user = mapper.Map<USERS_MASTERS>(request);

                // Encrypt before inserting
                user.Password = passwordVerifier.EncryptPassword(
                    request.Password);

                await userRepository.AddAsync(user, cancellationToken);
            }
            else
            {
                var existingUser = await userRepository.GetByIdAsync(request.UserId, cancellationToken);

                if (existingUser is null)
                {
                    return ServiceResultInfo<int>.ErrorResult(
                        "User not found.",
                        HttpStatusCode.NotFound);
                }

                // Map allowed fields onto the tracked entity.
                // Ensure UserProfile ignores Uid and Password.
                mapper.Map(request, existingUser);

                // Encrypt only when a new password is provided
                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    existingUser.Password = passwordVerifier.EncryptPassword(request.Password);
                }

                user = existingUser;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResultInfo<int>.SuccessResult(
                isNewUser
                    ? "User created successfully."
                    : "User updated successfully.",
                user.User_ID,
                isNewUser
                    ? HttpStatusCode.Created
                    : HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<UserTimeSpendDetailsResponseDto>> GetUserTimeSpendAsync(int userId, 
            CancellationToken cancellationToken = default)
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

        public async Task<ServiceResultInfo<List<ActiveUserResponseDto>>> GetActiveUsersAsync(
                CancellationToken cancellationToken = default)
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
    }
}
