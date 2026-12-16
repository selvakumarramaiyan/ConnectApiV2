using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub
{
    public class SoftSkillsDashboardService(ISoftSkillsDashboardRepository repository, 
        ILogger<SoftSkillsDashboardService> logger) : ISoftSkillsDashboardService
    {
        // Keep the existing configured TrackedProcessId value from your service.
        private const int TrackedProcessId = 19;

        public async Task<ServiceResultInfo<SoftSkillsDashboardResponseDto>> GetDashboardAsync(
            int actorUserId, bool isSuperAdmin, int? selectedUserId,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetDashboardAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | ActorUserId: {ActorUserId}, IsSuperAdmin: {IsSuperAdmin}, SelectedUserId: {SelectedUserId}",
                operationName, actorUserId, isSuperAdmin, selectedUserId);

            if (actorUserId <= 0)
                return ServiceResultInfo<SoftSkillsDashboardResponseDto>.ErrorResult("Invalid authenticated user.", HttpStatusCode.Unauthorized);

            if (isSuperAdmin && (!selectedUserId.HasValue || selectedUserId.Value <= 0))
                return ServiceResultInfo<SoftSkillsDashboardResponseDto>.ErrorResult("Please select a user.", HttpStatusCode.BadRequest);

            if (!isSuperAdmin && selectedUserId.HasValue && selectedUserId.Value != actorUserId)
            {
                logger.LogWarning(
                    "STEP:[2] | {Operation} | Unauthorized employee selection. ActorUserId: {ActorUserId}, SelectedUserId: {SelectedUserId}",
                    operationName, actorUserId, selectedUserId);

                return ServiceResultInfo<SoftSkillsDashboardResponseDto>.ErrorResult(
                    "You cannot access another user's dashboard.", HttpStatusCode.Forbidden);
            }

            var targetUserId = isSuperAdmin ? selectedUserId!.Value : actorUserId;

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<SoftSkillsDashboardResponseDto>(
                dbCall: async ct =>
                {
                    logger.LogInformation(
                        "STEP:[2] | {Operation} | Fetching summary. TargetUserId: {TargetUserId}",
                        operationName, targetUserId);

                    return await repository.GetDashboardAsync(targetUserId, TrackedProcessId, ct);
                },
                resultHandler: data =>
                    ServiceResultInfo<SoftSkillsDashboardResponseDto>.SuccessResult(
                        "Soft Skills dashboard summary retrieved successfully.",
                        data, HttpStatusCode.OK),
                logger: logger,
                operationName: operationName,
                logContext: new { actorUserId, targetUserId, trackedProcessId = TrackedProcessId },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<PagedResponseDto<SoftSkillsDashboardVideoResponseDto>>> GetGridAsync(
            int actorUserId, bool isSuperAdmin, int? selectedUserId,
            int page, int pageSize, string? search, string? sortBy,
            string? sortDirection, bool? isCompleted,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | ActorUserId: {ActorUserId}, IsSuperAdmin: {IsSuperAdmin}, SelectedUserId: {SelectedUserId}, Page: {Page}, PageSize: {PageSize}",
                operationName, actorUserId, isSuperAdmin, selectedUserId, page, pageSize);

            if (actorUserId <= 0)
                return ServiceResultInfo<PagedResponseDto<SoftSkillsDashboardVideoResponseDto>>.ErrorResult(
                    "Invalid authenticated user.", HttpStatusCode.Unauthorized);

            if (isSuperAdmin && (!selectedUserId.HasValue || selectedUserId.Value <= 0))
                return ServiceResultInfo<PagedResponseDto<SoftSkillsDashboardVideoResponseDto>>.ErrorResult(
                    "Please select a user.", HttpStatusCode.BadRequest);

            if (!isSuperAdmin && selectedUserId.HasValue && selectedUserId.Value != actorUserId)
            {
                logger.LogWarning(
                    "STEP:[2] | {Operation} | Unauthorized employee selection. ActorUserId: {ActorUserId}, SelectedUserId: {SelectedUserId}",
                    operationName, actorUserId, selectedUserId);

                return ServiceResultInfo<PagedResponseDto<SoftSkillsDashboardVideoResponseDto>>.ErrorResult(
                    "You cannot access another user's dashboard.", HttpStatusCode.Forbidden);
            }

            var targetUserId = isSuperAdmin ? selectedUserId!.Value : actorUserId;

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 1000);
            search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

            if (search?.Length > 200)
                return ServiceResultInfo<PagedResponseDto<SoftSkillsDashboardVideoResponseDto>>.ErrorResult(
                    "Search cannot exceed 200 characters.", HttpStatusCode.BadRequest);

            string[] allowedSortColumns = ["VId", "VideoTitle", "OrderId", "IsCompleted", "CompletedOn"];

            sortBy = allowedSortColumns.FirstOrDefault(x =>
                string.Equals(x, sortBy, StringComparison.OrdinalIgnoreCase)) ?? "OrderId";

            sortDirection = string.Equals(sortDirection, "DESC", StringComparison.OrdinalIgnoreCase)
                ? "DESC" : "ASC";

            logger.LogInformation(
                "STEP:[2] | {Operation} | Validation completed. TargetUserId: {TargetUserId}, Page: {Page}, PageSize: {PageSize}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                operationName, targetUserId, page, pageSize, sortBy, sortDirection);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<PagedResponseDto<SoftSkillsDashboardVideoResponseDto>>(
                dbCall: async ct =>
                {
                    var data = await repository.GetGridAsync(
                        targetUserId, TrackedProcessId, page, pageSize,
                        search, sortBy, sortDirection, isCompleted, ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Video grid retrieved. ReturnedCount: {ReturnedCount}, TotalCount: {TotalCount}",
                        operationName, data.Items.Count(), data.TotalCount);

                    return data;
                },
                resultHandler: data =>
                    ServiceResultInfo<PagedResponseDto<SoftSkillsDashboardVideoResponseDto>>.SuccessResult(
                        "Soft Skills dashboard video records retrieved successfully.",
                        data, HttpStatusCode.OK),
                logger: logger,
                operationName: operationName,
                logContext: new
                {
                    actorUserId,
                    targetUserId,
                    trackedProcessId = TrackedProcessId,
                    page,
                    pageSize,
                    search,
                    sortBy,
                    sortDirection,
                    isCompleted
                },
                cancellationToken: cancellationToken);
        }
    }
}
