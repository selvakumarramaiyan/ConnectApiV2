using AutoMapper;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Connect.Domain.Entities;
using System.Net;

namespace Connect.Application.Services
{
    public class UserService(IUserRepository userRepository, 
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
            if (request.Uid < 0)
            {
                return ServiceResultInfo<int>.ErrorResult("Invalid user ID.",
                    HttpStatusCode.BadRequest);
            }

            bool isNewUser = request.Uid == 0;
            User user;

            if (isNewUser)
            {
                if (string.IsNullOrWhiteSpace(request.Password))
                {
                    return ServiceResultInfo<int>.ErrorResult("Password is required.", HttpStatusCode.BadRequest);
                }

                user = mapper.Map<User>(request);

                // Encrypt before inserting
                user.Password = passwordVerifier.EncryptPassword(
                    request.Password);

                await userRepository.AddAsync(user, cancellationToken);
            }
            else
            {
                var existingUser = await userRepository.GetByIdAsync(request.Uid, cancellationToken);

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
                user.Uid,
                isNewUser
                    ? HttpStatusCode.Created
                    : HttpStatusCode.OK);
        }
    }
}
