using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ITechnicalSkillsModuleRepository
    {
        Task<List<TechnicalSkillsModuleResponseDto>> GetAllAsync(int? processId = null, CancellationToken cancellationToken = default);
        Task<TechnicalSkillsModuleResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<TechnicalSkillsModuleResponseDto> AddAsync(int processId, string training, CancellationToken cancellationToken = default);
        Task<TechnicalSkillsModuleResponseDto?> UpdateAsync(int vId, int processId, string training, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int vId, CancellationToken cancellationToken = default);
    }
}
