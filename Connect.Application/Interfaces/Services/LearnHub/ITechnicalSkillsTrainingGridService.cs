using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services.LearnHub;

public interface ITechnicalSkillsTrainingGridService
{
    Task<ServiceResultInfo<PagedResponseDto<T>>> GetGridAsync<T>(
        string gridType,
        TechnicalSkillsTrainingGridRequestDto request,
        int actorUserId,
        bool canManage,
        CancellationToken cancellationToken);
}