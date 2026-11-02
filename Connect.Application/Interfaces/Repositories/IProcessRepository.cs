using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IProcessRepository
    {
        Task AddAsync(ProcessMaster process, CancellationToken cancellationToken = default);
        Task<ProcessMaster?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken cancellationToken = default);
        Task<bool> ExistsByNameAsync(string processName, int? excludeId, CancellationToken cancellationToken = default);
        Task<ProcessResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<ProcessResponseDto>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default);
    }
}
