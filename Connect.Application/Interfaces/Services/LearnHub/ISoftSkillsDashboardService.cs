using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ISoftSkillsDashboardService
    {
        Task<ServiceResultInfo<SoftSkillsDashboardResponseDto>> GetDashboardAsync(int actorUserId,
            bool isSuperAdmin, int? selectedUserId, CancellationToken cancellationToken = default);
    }
}
