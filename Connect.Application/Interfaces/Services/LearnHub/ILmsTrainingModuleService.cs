using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ILmsTrainingModuleService
    {
        Task<ServiceResultInfo<List<LmsTrainingModuleResponseDto>>> GetAllAsync(int? processId = null, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<LmsTrainingModuleResponseDto>> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<LmsTrainingModuleResponseDto>> SaveAsync(SaveLmsTrainingModuleRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> DeleteAsync(int vId, CancellationToken cancellationToken = default);
    }
}
