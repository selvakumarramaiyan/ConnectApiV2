using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;


namespace Connect.Application.Interfaces.Services
{
    public interface IUserClientAssignService
    {
        Task<ServiceResultInfo<List<UserClientAssignResponseDto>>> GetAllAsync(int? userId, int? clientId, bool? active, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<UserClientAssignResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<UserClientAssignSaveResponseDto>> UpsertAsync(UserClientsAssignRequestDto request, string actorUsername, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<UserClientAssignDeleteResponseDto>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
