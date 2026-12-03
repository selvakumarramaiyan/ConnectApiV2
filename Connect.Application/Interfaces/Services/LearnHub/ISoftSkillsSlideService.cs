using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ISoftSkillsSlideService
    {
        Task<ServiceResultInfo<List<SoftSkillsSlideResponseDto>>> GetEmailEtiquetteSlidesAsync(
                CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<SoftSkillsSlideResponseDto>>> GetUsaIntroductionSlidesAsync(
                CancellationToken cancellationToken = default);
    }
}
