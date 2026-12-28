using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub;

public interface ITechnicalSkillsSubmoduleRepository
{
    Task<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>
        GetGridAsync(
            TechnicalSkillsSubmoduleGridRequestDto request,
            int actorUserId,
            CancellationToken cancellationToken);

    Task<TechnicalSkillsSubmoduleResponseDto?> GetByIdAsync(
        int vId,
        int actorUserId,
        CancellationToken cancellationToken);

    Task<TechnicalSkillsSubmoduleResponseDto?> SaveAsync(
        TechnicalSkillsSubmoduleRequestDto request,
        int actorUserId,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int vId,
        int actorUserId,
        CancellationToken cancellationToken);
}
