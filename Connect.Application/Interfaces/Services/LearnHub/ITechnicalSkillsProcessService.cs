using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ITechnicalSkillsProcessService
    {
        Task<ServiceResultInfo<List<TechnicalSkillsProcessResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<TechnicalSkillsProcessResponseDto>> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<TechnicalSkillsProcessResponseDto>> SaveAsync(TechnicalSkillsProcessRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> DeleteAsync(int vId, CancellationToken cancellationToken = default);
    }
}
