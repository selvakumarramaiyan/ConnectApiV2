using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Repositories
{
    public interface ICAPALogRepository
    {
        Task<PagedResponseDto<CAPALogResponseDto>> GetGridAsync( int loggedInUserId, string roleId, int month,  int year, int page, int pageSize, string? search, string? sortBy, string? sortDirection, long? capaId,long? referenceId, string? status,CancellationToken cancellationToken = default);
        Task AddAsync(CAPALog entity, CancellationToken cancellationToken = default);
        Task<CAPALog?> GetTrackedByIdAsync(long capaId,CancellationToken cancellationToken = default);
        Task<CAPALogResponseDto?> GetByIdAsync(long capaId,CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(long capaId,int userId, string Username, CancellationToken cancellationToken = default);

        //capa error master
        Task<List<CAPAErrorMaster>> GetCapaErrorAllAsync(CancellationToken ct);

        Task<CAPAErrorMaster?> GetCapaErrorByIdAsync(int id, CancellationToken ct);

        Task<CAPAErrorMaster?> GetCapaErrorTrackedByIdAsync(int id, CancellationToken ct);

        Task AddCapaErrorAsync(CAPAErrorMaster entity, CancellationToken ct);

        Task<bool> ExistsAsync(
            string errorName,
            int? parentErrorId,
            int excludeId,
            CancellationToken ct);

        Task<bool> ParentExistsAsync(int parentId, CancellationToken ct);

        Task<bool> HasChildrenAsync(int errorId, CancellationToken ct);
        //End
    }
}
