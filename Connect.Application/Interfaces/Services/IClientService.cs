using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;


namespace Connect.Application.Interfaces.Services
{
    public interface IClientService
    {
        Task<ServiceResultInfo<ClientSaveResponseDto>> UpsertAsync(ClientDemographicsRequestDto request, int userID, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientDemographicsResponseDto>> GetByIdAsync(int clientId,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientDeleteResponseDto>> ClientDeleteAsync(int clientId, int userId, string userName, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientDemographicsResponseDto>>> GetGridAsync(int page, int pageSize, string? search, string? sortBy, string? sortDirection, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientDropdownResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
