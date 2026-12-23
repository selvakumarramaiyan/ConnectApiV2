using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ITechnicalSkillsProcessRepository
    {
        Task<List<TechnicalSkillsProcessResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TechnicalSkillsProcessResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<TechnicalSkillsProcessResponseDto> AddAsync(string training, CancellationToken cancellationToken = default);
        Task<TechnicalSkillsProcessResponseDto?> UpdateAsync(int vId, string training, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int vId, CancellationToken cancellationToken = default);
    }
}
