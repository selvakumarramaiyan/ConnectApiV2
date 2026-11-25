using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Services.LearnHub.SoftSkills
{
    public interface ISoftSkillsSidebarService
    {
        Task<ServiceResultInfo<List<SoftSkillsSidebarResponseDto>>> GetSidebarAsync(CancellationToken cancellationToken = default);
    }
}
