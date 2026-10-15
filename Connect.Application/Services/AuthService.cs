using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using System.Net;

namespace Connect.Application.Services
{
    public class AuthService(IAuthRepository authRepository, IPasswordVerifier passwordVerifier) : IAuthService
    {
        public async Task<ServiceResultInfo<LoginResponseDto>> LoginAsync(LoginRequestDto request, 
            CancellationToken cancellationToken = default)
        {
            // Step 1: Get user by username.
            var user = await authRepository.GetUserByUsernameAsync(request.Username, cancellationToken);

            // Step 2: Validate user account.
            if (user is null || user.Active != 1)
            {
                return ServiceResultInfo<LoginResponseDto>.ErrorResult("Invalid username or password.", HttpStatusCode.Unauthorized);
            }

            // Step 3: Verify submitted password.
            bool isValidPassword = passwordVerifier.VerifyPassword(user.Password ?? string.Empty, request.Password);
            if (!isValidPassword)
            {
                return ServiceResultInfo<LoginResponseDto>.ErrorResult("Invalid username or password.", HttpStatusCode.Unauthorized);
            }

            // Step 4: Map user data to response DTO.
            var loginResponse = new LoginResponseDto
            {
                Uid = user.Uid,
                UserId = user.UserId,
                Username = user.Username,
                Firstname = user.Firstname,
                Lastname = user.Lastname,
                EmailAddress = user.EmailAddress,
                UserRole = user.UserRole,
                LoginType = user.LoginType
            };

            // Step 5: Return success response.
            return ServiceResultInfo<LoginResponseDto>.SuccessResult("Login successful.", loginResponse, HttpStatusCode.OK);
        }
    }
}
