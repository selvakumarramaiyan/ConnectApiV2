using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub;

public interface ITechnicalSkillsCourseService
{
    Task<ServiceResultInfo<PagedResponseDto<TechnicalSkillsCourseResponseDto>>> GetGridAsync(
        TechnicalSkillsCourseGridRequestDto request,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken);

    Task<ServiceResultInfo<TechnicalSkillsCourseDetailsResponseDto>>
        GetByIdAsync(
            int vId,
            int actorUserId,
            int roleId,
            CancellationToken cancellationToken);

    Task<ServiceResultInfo<TechnicalSkillsCourseDetailsResponseDto>>
        CreateAsync(
            TechnicalSkillsCourseRequestDto request,
            int actorUserId,
            int roleId,
            CancellationToken cancellationToken);

    Task<ServiceResultInfo<bool>> DeleteAsync(
        int vId,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken);
}
