using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientSowRepository
    {
        Task AddClientSowAsync(ClientSow sow, CancellationToken cancellationToken = default);
        Task<ClientSow?> GetTrackedClientSowByIdAsync(int sowId, int clientId, bool activeOnly, CancellationToken cancellationToken = default);
        Task<ClientSowResponseDto?> GetClientSowByIdAsync(int sowId, CancellationToken cancellationToken = default);
        Task<List<ClientSowResponseDto>> GetClientSowsAsync(int clientId, int? processId, bool includeInactive, CancellationToken cancellationToken = default);

        Task<PagedResponseDto<ClientSowResponseDto>> GetGridAsync( int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool includeInactive, int? processId, CancellationToken cancellationToken = default);
    }
}
