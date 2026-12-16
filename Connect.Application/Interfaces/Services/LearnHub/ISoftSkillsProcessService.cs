using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Services.LearnHub
{
    public interface ISoftSkillsProcessService
    {
        Task<ServiceResultInfo<List<SoftSkillsProcessResponseDto>>> GetProcessesAsync(CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsProcessResponseDto>> SaveProcessAsync(
            SoftSkillsProcessRequestDto request, CancellationToken cancellationToken = default);      
        Task<ServiceResultInfo<SoftSkillsDeleteResultDto>> DeleteAsync( string deleteType, int vId, CancellationToken cancellationToken = default);
    }
}
