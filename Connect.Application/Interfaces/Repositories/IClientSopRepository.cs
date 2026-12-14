using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientSopRepository
    {
        Task AddClientSopAsync(ClientSop sop, CancellationToken cancellationToken = default);
        Task<PagedResponseDto<ClientSopResponseDto>> GetGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool includeInactive, CancellationToken cancellationToken = default);
        Task<ClientSop?> GetTrackedClientSopByIdAsync(int sopId, int clientId, int? activityId, bool activeOnly, CancellationToken cancellationToken = default);
        Task<ClientSopResponseDto?> GetClientSopByIdAsync(int sopId, CancellationToken cancellationToken = default);
        Task<List<ClientSopResponseDto>> GetClientSopsAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default);
    }
}
