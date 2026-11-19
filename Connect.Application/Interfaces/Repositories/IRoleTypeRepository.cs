using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IRoleTypeRepository
    {
        Task AddAsync(RoleType role, CancellationToken cancellationToken = default);
        Task<RoleType?> GetTrackedByIdAsync(int roleId, bool activeOnly, CancellationToken cancellationToken = default);
        Task<bool> ExistsByNameAsync(string roleName, int? excludeId, CancellationToken cancellationToken = default);
        Task<RoleTypeResponseDto?> GetByIdAsync(int roleId, CancellationToken cancellationToken = default);
        Task<List<RoleTypeResponseDto>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default);
    }

}
