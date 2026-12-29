using Connect.Domain.Entities.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ITechnicalSkillsProcessRepository
    {
        Task<List<TechnicalSkillsProcessResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TechnicalSkillsProcessResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<TechnicalSkillsMenuListMaster?> GetTrackedAsync(int vId, CancellationToken cancellationToken);
        Task AddAsync(TechnicalSkillsMenuListMaster entity, CancellationToken cancellationToken);
        Task<bool> DeleteHierarchyAsync(string deleteType, int vId, CancellationToken cancellationToken);
    }

}
