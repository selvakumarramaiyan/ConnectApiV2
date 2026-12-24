using Connect.Application.Common.Models;
using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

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

        Task<List<DropdownItemDto>> GetProductionUsersAsync(
                int clientId,
                int actorUserId,
                string roleId,
                string dropdownType,
                CancellationToken cancellationToken);

        Task<List<DropdownItemDto>> GetAssignableUsersAsync(
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken);

        Task<AssignProductionResponseDto> AssignProductionAsync(
            int productionId,
            int clientId,
            int assignedToUserId,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken);

        Task<DeleteProductionResponseDto> DeleteProductionAsync(
            int productionId,
            int clientId,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken);

        Task<List<ProcessHierarchyResponseDto>> GetProcessHierarchyAsync(
            int clientId,
            CancellationToken cancellationToken);

    }
}
