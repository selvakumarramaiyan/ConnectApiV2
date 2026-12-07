using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ISoftSkillsArchiveRepository
    {
        Task<List<SoftSkillsArchiveResponseDto>> GetArchivesAsync(CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveResponseDto?> GetByIdAsync(int downId, CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveResponseDto?> SaveArchiveAsync(SaveSoftSkillsArchiveRequestDto request, string actorUserName, string? fileName, string? storedPath, string? expectedFilePath, CancellationToken cancellationToken = default);
        Task<bool> DeleteArchiveAsync(int downId, CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveFileInfoDto?> GetFileInfoAsync(int downId, CancellationToken cancellationToken = default);
    }
}
