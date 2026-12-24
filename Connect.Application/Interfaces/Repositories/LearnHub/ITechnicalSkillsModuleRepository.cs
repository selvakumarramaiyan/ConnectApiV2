using Connect.Domain.Entities.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ITechnicalSkillsModuleRepository
    {
        Task<List<TechnicalSkillsModuleResponseDto>> GetAllAsync(int? processId = null, CancellationToken cancellationToken = default);
        Task<TechnicalSkillsModuleResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<TechnicalSkillsMenuListMaster?> GetTrackedAsync(int vId, CancellationToken cancellationToken);
        Task AddAsync(TechnicalSkillsMenuListMaster entity, CancellationToken cancellationToken);
    }
}
