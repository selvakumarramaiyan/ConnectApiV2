using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IMiscellaneousMasterRepository
    {
        Task AddAsync(MiscellaneousMaster item, CancellationToken cancellationToken = default);
        Task<MiscellaneousMaster?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken cancellationToken = default);
        Task<bool> ExistsByTypeAndCodeAsync(string masterType, string masterCode, int? excludeId, CancellationToken cancellationToken = default);
        Task<MiscellaneousMasterResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<MiscellaneousMasterResponseDto>> GetAllAsync(string? masterType, bool includeInactive, CancellationToken cancellationToken = default);
    }
}
