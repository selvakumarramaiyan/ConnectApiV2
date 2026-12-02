using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Services.LearnHub.SoftSkills
{
    public interface ISoftSkillsDashboardService
    {
        Task<ServiceResultInfo<SoftSkillsDashboardResponseDto>> GetDashboardAsync(int actorUserId,
            bool isSuperAdmin, int? selectedUserId, CancellationToken cancellationToken = default);
    }
}
