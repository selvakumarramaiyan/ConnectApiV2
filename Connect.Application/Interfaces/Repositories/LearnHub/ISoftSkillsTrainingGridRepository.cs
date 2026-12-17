using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ISoftSkillsTrainingGridRepository
    {
        Task<PagedResponseDto<T>> GetGridAsync<T>(string gridType, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active,
            CancellationToken cancellationToken = default);
    }
}
