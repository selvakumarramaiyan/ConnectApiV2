using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Common.Models;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IProductionRepository
    {
        Task<PagedResponseDto<ProductionListResponseDto>> GetGridAsync(ProductionListRequestDto request, int actorUserId, string roleId, int page, int pageSize, CancellationToken cancellationToken = default);
        
        Task<ProductionDetailsResponseDto?> GetByIdAsync(
                int productionId,
                int actorUserId,
                string roleId,
                CancellationToken cancellationToken = default);

        Task<ProductionWriteResult> SaveAsync(
                int? productionId,
                ProductionSaveRequestDto request, 
                ProductionPatchOperation? patchOperation,
                int actorUserId,
                string roleId,
                bool createCapa,
                CancellationToken cancellationToken = default);
    }
}
