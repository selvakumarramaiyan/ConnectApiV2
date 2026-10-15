using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ServiceResultInfo<LoginResponseDto>> LoginAsync(LoginRequestDto request, 
            CancellationToken cancellationToken = default);
    }
}
