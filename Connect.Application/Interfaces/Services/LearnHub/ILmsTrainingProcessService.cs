using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ILmsTrainingProcessService
    {
        Task<ServiceResultInfo<List<LmsTrainingProcessResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<LmsTrainingProcessResponseDto>> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<LmsTrainingProcessResponseDto>> SaveAsync(SaveLmsTrainingProcessRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> DeleteAsync(int vId, CancellationToken cancellationToken = default);
    }
}
