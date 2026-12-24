using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Repositories.LearnHub;

public interface ITechnicalSkillsTrainingGridRepository
{
    Task<PagedResponseDto<T>> GetGridAsync<T>(
        string gridType,
        TechnicalSkillsTrainingGridRequestDto request,
        int actorUserId,
        CancellationToken cancellationToken);
}