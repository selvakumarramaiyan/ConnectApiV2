using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub;

public interface ITechnicalSkillsCourseRepository
{
    Task<PagedResponseDto<TechnicalSkillsCourseResponseDto>> GetGridAsync(
        TechnicalSkillsCourseGridRequestDto request,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken);

    Task<TechnicalSkillsCourseDetailsResponseDto?> GetByIdAsync(
        int vId,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken,
        bool includeNonVideo = false);

    Task<int> CreateAsync(
        TechnicalSkillsCourseRequestDto request,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int vId,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken);
}
