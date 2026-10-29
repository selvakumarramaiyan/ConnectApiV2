using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IClientService
    {
        Task<ServiceResultInfo<ClientSaveResponseDto>> UpsertAsync(ClientDemographicsRequestDto request,
            CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientDemographicsResponseDto>> GetByIdAsync(int clientId,
            CancellationToken cancellationToken = default);
    }
}
