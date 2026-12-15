using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ISoftSkillsDashboardRepository
    {
        Task<SoftSkillsDashboardResponseDto> GetDashboardAsync(int userId, int trackedProcessId, CancellationToken cancellationToken = default);

        Task<PagedResponseDto<SoftSkillsDashboardVideoResponseDto>> GetGridAsync(int userId, int trackedProcessId, int page, int pageSize,
            string? search, string? sortBy, string? sortDirection, bool? isCompleted, CancellationToken cancellationToken = default);
    }
}
