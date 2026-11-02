using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Services
{
    public interface IProcessService
    {
        Task<ServiceResultInfo<ProcessSaveResponseDto>> UpsertAsync(ProcessRequestDto request,int UserID,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ProcessResponseDto>> GetByIdAsync(int id,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<ProcessResponseDto>>> GetAllAsync(bool includeInactive = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ProcessDeleteResponseDto>> DeleteAsync(int id, int userId,
            CancellationToken cancellationToken = default);
    }
}
