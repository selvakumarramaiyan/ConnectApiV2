
using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface ICapaErrorsRepository
    {
      
        Task<List<CAPAErrorMaster>> GetCapaErrorAllAsync(string type, int? errorId, CancellationToken ct);
        Task<CAPAErrorMaster?> GetCapaErrorByIdAsync(int id, CancellationToken ct);
        Task<CAPAErrorMaster?> GetCapaErrorTrackedByIdAsync(int id, CancellationToken ct);
        Task AddCapaErrorAsync(CAPAErrorMaster entity, CancellationToken ct);
        Task<bool> ExistsAsync(string errorName, int? parentErrorId, int excludeId, CancellationToken ct);
        Task<bool> ParentExistsAsync(int parentId, CancellationToken ct);
        Task<bool> HasChildrenAsync(int errorId, CancellationToken ct);
     
    }
}
