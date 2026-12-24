using Connect.Application.Common.Models;
using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IProductionService
    {
        Task<ServiceResultInfo<PagedResponseDto<ProductionListResponseDto>>> GetGridAsync(ProductionListRequestDto request, int actorUserId, string roleId, int page, int pageSize, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ProductionDetailsResponseDto>> GetByIdAsync(int productionId, int actorUserId, string roleId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ProductionUpsertResponseDto>> CreateAsync(
            ProductionSaveRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ProductionUpsertResponseDto>> UpdateAsync(
            int productionId,
            ProductionEditRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ProductionUpsertResponseDto>> PatchAsync(
            int productionId,
            ProductionPatchRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ProductionUpsertResponseDto>> UpdateAuditAsync(
            int productionId,
            ProductionAuditEditRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<PagedResponseDto<DropdownItemDto>>> GetProductionUsersAsync(
            int clientId,
            int actorUserId,
            string roleId,
            string dropdownType,
            CancellationToken cancellationToken);

        Task<ServiceResultInfo<PagedResponseDto<DropdownItemDto>>> GetAssignableUsersAsync(
                int actorUserId,
                string roleId,
                CancellationToken cancellationToken);

        Task<ServiceResultInfo<AssignProductionResponseDto>> AssignProductionAsync(
                int productionId,
                AssignProductionRequestDto request,
                int actorUserId,
                string roleId,
                CancellationToken cancellationToken);

        Task<ServiceResultInfo<DeleteProductionResponseDto>> DeleteProductionAsync(
            int productionId,
            DeleteProductionRequestDto request,
            int actorUserId,
            string roleId,
            CancellationToken cancellationToken);

        Task<DownloadFileModel?> DownloadProcessHierarchyAsync(
            int clientId,
            int actorUserId,
            CancellationToken cancellationToken);

        Task<DownloadFileModel?> DownloadMissingProductionTemplateAsync(
            int actorUserId,
            CancellationToken cancellationToken);

    }
}
