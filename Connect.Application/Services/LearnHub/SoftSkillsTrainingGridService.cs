using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub
{
    public class SoftSkillsTrainingGridService(ISoftSkillsTrainingGridRepository repository,
        ILogger<SoftSkillsTrainingGridService> logger) : ISoftSkillsTrainingGridService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<T>>> GetGridAsync<T>(string gridType, int page, int pageSize,
            string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            gridType = gridType?.Trim().ToUpperInvariant() ?? string.Empty;

            if (gridType is not ("PROCESS" or "MODULE" or "SUBPROCESS"))
                return ServiceResultInfo<PagedResponseDto<T>>.ErrorResult(
                    "Invalid Soft Skills grid type.", HttpStatusCode.BadRequest);

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1,1000);

            search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

            if (search?.Length > 200)
                return ServiceResultInfo<PagedResponseDto<T>>.ErrorResult(
                    "Search cannot exceed 200 characters.",
                    HttpStatusCode.BadRequest);

            sortDirection = string.Equals(
                sortDirection, "DESC", StringComparison.OrdinalIgnoreCase)
                ? "DESC"
                : "ASC";

            logger.LogInformation(
                "STEP:[1] | {Operation} | GridType: {GridType}, Page: {Page}, PageSize: {PageSize}",
                operationName, gridType, page, pageSize);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<
                PagedResponseDto<T>>(
                dbCall: ct => repository.GetGridAsync<T>(
                    gridType,
                    page,
                    pageSize,
                    search,
                    sortBy,
                    sortDirection,
                    active,
                    ct),

                resultHandler: data =>
                    ServiceResultInfo<PagedResponseDto<T>>.SuccessResult(
                        "Soft Skills grid retrieved successfully.",
                        data,
                        HttpStatusCode.OK),

                logger: logger,
                operationName: operationName,
                logContext: new
                {
                    GridType = gridType,
                    Page = page,
                    PageSize = pageSize,
                    SortBy = sortBy,
                    SortDirection = sortDirection
                },
                cancellationToken: cancellationToken);
        }
    }
}
