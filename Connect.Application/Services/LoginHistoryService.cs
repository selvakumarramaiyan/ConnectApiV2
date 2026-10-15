using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using System.Net;

namespace Connect.Application.Services
{
    public class LoginHistoryService(ILoginHistoryRepository loginHistoryRepository) : ILoginHistoryService
    {
        public async Task<ServiceResultInfo<List<LoginHistoryResponseDto>>>GetByUidAsync(
            int uid, CancellationToken cancellationToken = default)
        {
            if (uid <= 0)
            {
                return ServiceResultInfo<List<LoginHistoryResponseDto>>.ErrorResult(
                        "Invalid user ID.", HttpStatusCode.BadRequest);
            }

            var history = await loginHistoryRepository.GetByUidAsync(uid, cancellationToken);

            return ServiceResultInfo<List<LoginHistoryResponseDto>>.SuccessResult("Login history retrieved successfully.",
                    history, HttpStatusCode.OK);
        }
    }
}
