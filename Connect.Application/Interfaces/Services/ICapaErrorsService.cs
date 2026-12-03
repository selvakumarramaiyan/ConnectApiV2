using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface ICapaErrorsService
    {
 
        Task<ServiceResultInfo<List<CAPAErrorMasterResponseDto>>> GetCapaErrorAllAsync(string type, int? errorId, CancellationToken ct = default);
        Task<ServiceResultInfo<CAPAErrorMasterResponseDto>> GetCapaErrorByIdAsync(int id, CancellationToken ct = default);
        Task<ServiceResultInfo<CAPAErrorMasterResponseDto>> CapaErrorUpsertAsync(CAPAErrorMasterRequestDto request, int userId, CancellationToken ct = default);
        Task<ServiceResultInfo<bool>> CapaErrorDeleteAsync(int id, CancellationToken ct = default);
        
    }
}
