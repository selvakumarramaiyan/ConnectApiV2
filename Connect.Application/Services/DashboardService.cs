using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Net;

namespace Connect.Application.Services
{
    public class DashboardService(IDashboardRepository repository, ILogger<DashboardService> logger) : IDashboardService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<HoursAvailabilityResponseDto>>>GetGridAsync(
            int clientId, int year, int page = 1, int pageSize = 50, string? search = null,
            string? sortBy = "MonthId", string? sortDirection = "asc", bool? active = false,
            CancellationToken cancellationToken = default)
        {
            using var scope = logger.BeginScope("ClientId: {ClientId} | Year: {Year} | TraceId: {TraceId}",
                clientId, year, Activity.Current?.TraceId.ToString());

            logger.LogInformation("STEP:[2] | GetGridAsync | Hours availability grid request received. " +
                "Page: {Page}, PageSize: {PageSize}, HasSearch: {HasSearch}, Active: {Active}",
                page, pageSize, !string.IsNullOrWhiteSpace(search), active == true);

            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            sortDirection = string.IsNullOrWhiteSpace(sortDirection)
                ? "asc"
                : sortDirection.Trim().ToLowerInvariant();

            sortBy = sortBy?.Trim().ToLowerInvariant() switch
            {
                null or "" or "month" or "monthid" => "MonthId",
                "hrsavl" => "HrsAvl",
                "ftebilled" => "FteBilled",
                _ => null
            };

            // Input validation
            string? error = null;

            if (clientId <= 0)
                error = "Client ID must be greater than zero.";

            else if (year is < 1 or > 9999)
                error = "Year must be between 1 and 9999.";

            else if (page < 1)
                error = "Page must be greater than zero.";

            else if (pageSize is < 1 or > 200)
                error = "Page size must be between 1 and 200.";

            else if (sortBy is null)
                error = "Sort by MonthId, HrsAvl or FteBilled.";

            else if (sortDirection is not ("asc" or "desc"))
                error = "Sort direction must be 'asc' or 'desc'.";

            if (error is not null)
            {
                logger.LogWarning("STEP:[3] | GetGridAsync | {ValidationError}", error);
                return ServiceResultInfo<PagedResponseDto<HoursAvailabilityResponseDto>>
                    .ErrorResult(error, HttpStatusCode.BadRequest);
            }

            logger.LogInformation("STEP:[5] | GetGridAsync | Validation completed. " +
                "SortBy: {SortBy}, SortDirection: {SortDirection}", sortBy, sortDirection);

            var response = await repository.GetGridAsync(clientId, year, page, pageSize,
                search, sortBy, sortDirection, active ?? false, cancellationToken);

            logger.LogInformation("STEP:[11] | GetGridAsync | Hours availability retrieved successfully. " +
                "ReturnedCount: {ReturnedCount}, TotalCount: {TotalCount}, TotalPages: {TotalPages}",
                response.Items.Count(), response.TotalCount, response.TotalPages);

            return ServiceResultInfo<PagedResponseDto<HoursAvailabilityResponseDto>>.SuccessResult(
                "Hours availability retrieved successfully.", response, HttpStatusCode.OK);
        }
    }
}
