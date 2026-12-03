using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ISoftSkillsModuleService
    {
        Task<ServiceResultInfo<List<SoftSkillsModuleResponseDto>>> GetModulesAsync(CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<SoftSkillsModuleSaveResponseDto>> SaveModuleAsync(
            SoftSkillsModuleRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsModuleDeleteResponseDto>> DeleteModuleAsync(int vId,
            CancellationToken cancellationToken = default);
    }
}
