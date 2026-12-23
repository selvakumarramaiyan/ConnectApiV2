using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub;

public interface ITechnicalSkillsSubmoduleGridRepository
{
    Task<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>
        GetGridAsync(
            TechnicalSkillsSubmoduleGridRequestDto request,
            int actorUserId,
            CancellationToken cancellationToken);
}