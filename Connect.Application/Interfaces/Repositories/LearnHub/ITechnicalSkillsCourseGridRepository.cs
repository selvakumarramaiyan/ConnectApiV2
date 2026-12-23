using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;
using System.Threading;
using System.Threading.Tasks;

namespace Connect.Application.Interfaces.Repositories.LearnHub;

public interface ITechnicalSkillsCourseGridRepository
{
    Task<PagedResponseDto<TechnicalSkillsCourseResponseDto>> GetGridAsync(
        TechnicalSkillsCourseGridRequestDto request,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken);
}
