using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IProductionRepository
    {
        Task<PagedResponseDto<ProductionListResponseDto>> GetGridAsync(ProductionListRequestDto request, int actorUserId, string roleId, int page, int pageSize, CancellationToken cancellationToken = default);
    }
}
