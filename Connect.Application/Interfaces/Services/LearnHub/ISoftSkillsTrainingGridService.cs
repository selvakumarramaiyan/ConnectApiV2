using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ISoftSkillsTrainingGridService
    {
        Task<ServiceResultInfo<PagedResponseDto<T>>> GetGridAsync<T>(string gridType, int page,
            int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default);
    }
}
