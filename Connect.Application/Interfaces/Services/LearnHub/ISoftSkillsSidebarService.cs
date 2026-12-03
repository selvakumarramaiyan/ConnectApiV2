using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ISoftSkillsSidebarService
    {
        Task<ServiceResultInfo<List<SoftSkillsSidebarResponseDto>>> GetSidebarAsync(CancellationToken cancellationToken = default);
    }
}
