using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientMsaRepository
    {
        Task AddClientMsaAsync(ClientMsa msa, CancellationToken cancellationToken = default);
        Task<ClientMsa?> GetTrackedClientMsaByIdAsync(int msaId, int clientId, bool activeOnly, CancellationToken cancellationToken = default);
        Task<ClientMsaResponseDto?> GetClientMsaByIdAsync(int msaId, CancellationToken cancellationToken = default);
        Task<List<ClientMsaResponseDto>> GetClientMsasAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default);
        Task<PagedResponseDto<ClientMsaResponseDto>> GetGridAsync(
    int clientId,
    int page,
    int pageSize,
    string? search,
    string? sortBy,
    string? sortDirection,
    bool includeInactive,
    CancellationToken cancellationToken = default);
    }
}
