using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills
{
    public interface ISoftSkillsArchiveRepository
    {
        Task<List<SoftSkillsArchiveResponseDto>> GetArchivesAsync(CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveResponseDto?> GetByIdAsync(int downId, CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveResponseDto?> SaveArchiveAsync(SaveSoftSkillsArchiveRequestDto request, string actorUserName,
            CancellationToken cancellationToken = default);
        Task<bool> DeleteArchiveAsync(int downId, CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveFileInfoDto?> GetFileInfoAsync(int downId, CancellationToken cancellationToken = default);
        Task<bool> UpdateArchiveFileAsync(int downId, string? expectedFilePath,
            string fileName, string storedPath, CancellationToken cancellationToken = default);
    }
}
