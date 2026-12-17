using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Services
{
    public interface IMiscellaneousMasterService
    {
        Task<ServiceResultInfo<MiscellaneousMasterSaveResponseDto>> UpsertAsync(MiscellaneousMasterRequestDto request, int ActorUserId,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<MiscellaneousMasterResponseDto?>> GetByIdAsync(int id,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<MiscellaneousMasterResponseDto>>> GetAllAsync(string? masterType = null, bool includeInactive = false,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<MiscellaneousMasterDeleteResponseDto>> DeleteAsync(int id, int userId,CancellationToken cancellationToken = default);
    }
}
