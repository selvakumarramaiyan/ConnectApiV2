using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ILmsTrainingModuleRepository
    {
        Task<List<LmsTrainingModuleResponseDto>> GetAllAsync(int? processId = null, CancellationToken cancellationToken = default);
        Task<LmsTrainingModuleResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<LmsTrainingModuleResponseDto> AddAsync(int processId, string training, CancellationToken cancellationToken = default);
        Task<LmsTrainingModuleResponseDto?> UpdateAsync(int vId, int processId, string training, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int vId, CancellationToken cancellationToken = default);
    }
}
