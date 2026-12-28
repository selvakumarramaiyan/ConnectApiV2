using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ITechnicalSkillsModuleService
    {
        Task<ServiceResultInfo<List<TechnicalSkillsModuleResponseDto>>> GetAllAsync(int? processId = null, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<TechnicalSkillsModuleResponseDto>> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<TechnicalSkillsModuleResponseDto>> SaveAsync(TechnicalSkillsModuleRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> DeleteAsync(int vId, CancellationToken cancellationToken = default);
    }
}
