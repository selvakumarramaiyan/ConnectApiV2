using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Services.LearnHub.SoftSkills
{
    public interface ISoftSkillsSlideService
    {
        Task<ServiceResultInfo<List<SoftSkillsSlideResponseDto>>> GetEmailEtiquetteSlidesAsync(
                CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<SoftSkillsSlideResponseDto>>> GetUsaIntroductionSlidesAsync(
                CancellationToken cancellationToken = default);
    }
}
