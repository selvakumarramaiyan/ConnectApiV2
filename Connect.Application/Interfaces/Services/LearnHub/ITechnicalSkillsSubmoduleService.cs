using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub;

public interface ITechnicalSkillsSubmoduleService
{
    Task<ServiceResultInfo<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>>
        GetGridAsync(
            TechnicalSkillsSubmoduleGridRequestDto request,
            int actorUserId,
            bool canManage,
            CancellationToken cancellationToken);

    Task<ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>>
        GetByIdAsync(
            int vId,
            int actorUserId,
            CancellationToken cancellationToken);

    Task<ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>>
        SaveAsync(
            TechnicalSkillsSubmoduleRequestDto request,
            int actorUserId,
            CancellationToken cancellationToken);

    Task<ServiceResultInfo<bool>> DeleteAsync(
        int vId,
        int actorUserId,
        CancellationToken cancellationToken);
}
