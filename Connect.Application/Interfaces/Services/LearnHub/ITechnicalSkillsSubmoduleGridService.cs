using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub;

public interface ITechnicalSkillsSubmoduleGridService
{
    Task<ServiceResultInfo<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>>
        GetGridAsync(
            TechnicalSkillsSubmoduleGridRequestDto request,
            int actorUserId,
            bool canManage,
            CancellationToken cancellationToken);
}