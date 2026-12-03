using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;


namespace Connect.Application.Interfaces.Services
{
    public interface ICAPALogService
    {
        Task<ServiceResultInfo<PagedResponseDto<CAPALogResponseDto>>> GetGridAsync(int loggedInUserId,string roleId,int month,int year,int page,int pageSize,string? search,string? sortBy,string? sortDirection,long? capaId,long? referenceId,string? status,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<CAPASaveResponseDto>> UpsertAsync(CAPALogRequestDto request,int userId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<CAPALogResponseDto>> GetByIdAsync(long capaId,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> DeleteAsync(long capaId,int userId, string Username,CancellationToken cancellationToken = default);

    }
}
