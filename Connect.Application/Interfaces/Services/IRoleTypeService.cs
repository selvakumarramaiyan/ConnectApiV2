using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Services
{
    public interface IRoleTypeService
    {
        Task<ServiceResultInfo<RoleTypeSaveResponseDto>> UpsertAsync(RoleTypeRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<RoleTypeResponseDto>> GetByIdAsync(int roleId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<RoleTypeResponseDto>>> GetAllAsync(bool includeInactive = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<RoleTypeDeleteResponseDto>> DeleteAsync(int roleId,
            CancellationToken cancellationToken = default);
    }
}
