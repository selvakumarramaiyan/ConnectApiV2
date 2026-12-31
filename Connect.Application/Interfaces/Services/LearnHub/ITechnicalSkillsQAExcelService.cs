using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub;

public interface ITechnicalSkillsQAExcelService
{
    Task<byte[]> DownloadTemplateAsync(int actorUserId, CancellationToken cancellationToken);

    Task<ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>> UploadAsync(
        int courseVId, TechnicalSkillsQAUploadRequestDto request,
        int actorUserId, CancellationToken cancellationToken);
}
