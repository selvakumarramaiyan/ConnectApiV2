using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ISoftSkillsArchiveRepository
    {
        Task<PagedResponseDto<SoftSkillsArchiveResponseDto>> GetGridAsync(
            int page,
            int pageSize,
            string? search,
            string? sortBy,
            string? sortDirection,
            bool? active,
            CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveResponseDto?> GetByIdAsync(int downId, CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveResponseDto?> SaveArchiveAsync(SaveSoftSkillsArchiveRequestDto request, string actorUserName, string? fileName, string? storedPath, string? expectedFilePath, CancellationToken cancellationToken = default);
        Task<bool> DeleteArchiveAsync(int downId, CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveFileInfoDto?> GetFileInfoAsync(int downId, CancellationToken cancellationToken = default);
    }
}
