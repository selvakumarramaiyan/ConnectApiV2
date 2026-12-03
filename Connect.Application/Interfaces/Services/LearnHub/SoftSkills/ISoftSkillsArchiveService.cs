using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Services.LearnHub.SoftSkills
{
    public interface ISoftSkillsArchiveService
    {
        Task<ServiceResultInfo<List<SoftSkillsArchiveResponseDto>>> GetArchivesAsync(CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsArchiveResponseDto>> GetByIdAsync(int downId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsArchiveResponseDto>> SaveArchiveAsync(SaveSoftSkillsArchiveRequestDto request,
            string actorUserName, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> DeleteArchiveAsync(int downId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsArchiveResponseDto>> UploadArchiveFileAsync(int downId, SoftSkillsArchiveUploadRequest upload,
            CancellationToken cancellationToken = default);
        Task<SoftSkillsArchiveFileResponseDto> GetArchiveFileAsync(int downId,
            CancellationToken cancellationToken = default);
    }
}
