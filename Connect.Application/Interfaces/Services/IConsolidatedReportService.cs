
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IConsolidatedReportService
    {
        Task<ServiceResultInfo<ConsolidatedReportStreamDto?>> GetConsolidatedReportAsync(ConsolidatedReportRequestDto request, int actorUserId, string actorRoleId, CancellationToken cancellationToken);
    }
}
