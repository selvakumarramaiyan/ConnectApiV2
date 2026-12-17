using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ISoftSkillsArchiveService
    {
        Task<ServiceResultInfo<PagedResponseDto<SoftSkillsArchiveResponseDto>>> GetGridAsync(int page, int pageSize, string? search, string? sortBy,
            string? sortDirection, bool? active, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsArchiveResponseDto>> GetByIdAsync(int downId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsArchiveResponseDto>> SaveArchiveAsync(SaveSoftSkillsArchiveRequestDto request, string actorUserName, SoftSkillsArchiveUploadRequest? upload, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> DeleteArchiveAsync(int downId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsArchiveFileResponseDto>> GetArchiveFileResultAsync(int downId, CancellationToken cancellationToken = default);
    }
}
