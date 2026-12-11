using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Services;
using Connect.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services
{
    public class AgencyService(IAgencyRepository agencyRepository, ILogger<AgencyService> logger) : IAgencyService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<AgencyResponseDto>>> GetGridAsync(int page = 1, int pageSize = 10,
            string? search = null, string? sortBy = "AgencyName", string? sortDirection = "asc",
            bool? active = true, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetGridAsync | Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}, Active: {Active}",
                page, pageSize, search, sortBy, sortDirection, active);

            if (page < 1)
                return ServiceResultInfo<PagedResponseDto<AgencyResponseDto>>.ErrorResult("Page must be greater than zero.");

            if (pageSize is < 1 or > 100)
                return ServiceResultInfo<PagedResponseDto<AgencyResponseDto>>.ErrorResult("Page size must be between 1 and 100.");

            if (!string.IsNullOrWhiteSpace(sortDirection) &&
                !sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
                !sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
                return ServiceResultInfo<PagedResponseDto<AgencyResponseDto>>.ErrorResult("Sort direction must be 'asc' or 'desc'.");

            sortBy = string.IsNullOrWhiteSpace(sortBy) ? "AgencyName" : sortBy.Trim();

            if (!new[] { "AgencyID", "AgencyName", "Active" }.Contains(sortBy, StringComparer.OrdinalIgnoreCase))
                return ServiceResultInfo<PagedResponseDto<AgencyResponseDto>>.ErrorResult("Invalid sort column.");

            logger.LogInformation("STEP:[2] | GetGridAsync | Fetching agency records");

            var (items, totalCount) = await agencyRepository.GetGridAsync(page, pageSize, search, sortBy,
                sortDirection, active, cancellationToken);

            var response = new PagedResponseDto<AgencyResponseDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Columns =
                [
                    new GridColumnDto { Field = "agencyID", Header = "Agency ID", Type = "number", Sortable = true, SortKey = "AgencyID" },
                    new GridColumnDto { Field = "agencyName", Header = "Agency Name", Type = "text", Sortable = true, SortKey = "AgencyName" },
                    new GridColumnDto { Field = "active", Header = "Active", Type = "boolean", Sortable = true, SortKey = "Active" }
                ],
                Actions =
                [
                    new GridActionDto { Label = "Edit", Type = "button", Method = "editAgency", Icon = "pi pi-pencil" },
                    new GridActionDto { Label = "Deactivate", Type = "button", Method = "deleteAgency", Variant = "danger", Icon = "pi pi-trash" }
                ],
                Filters =
                [
                    new GridFilterDto { Field = "active", Label = "Active Only", InputType = "checkbox" }
                ]
            };

            logger.LogInformation("STEP:[3] | GetGridAsync | ReturnedCount: {ReturnedCount}, TotalCount: {TotalCount}, TotalPages: {TotalPages}",
                items.Count, response.TotalCount, response.TotalPages);

            return ServiceResultInfo<PagedResponseDto<AgencyResponseDto>>.SuccessResult(
                "Agencies retrieved successfully.", response, HttpStatusCode.OK);
        }


        public async Task<ServiceResultInfo<AgencyResponseDto>> GetByIdAsync(int agencyId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | AgencyId: {AgencyId}", agencyId);
            if (agencyId <= 0)
                return ServiceResultInfo<AgencyResponseDto>.ErrorResult("A valid Agency ID is required.");

            var agency = await agencyRepository.GetByIdAsync(agencyId, cancellationToken);
            if (agency is null)
                return ServiceResultInfo<AgencyResponseDto>.ErrorResult("Agency not found.", HttpStatusCode.NotFound);

            logger.LogInformation("STEP:[2] | GetByIdAsync | Completed. AgencyId: {AgencyId}", agencyId);
            return ServiceResultInfo<AgencyResponseDto>.SuccessResult("Agency retrieved successfully.", agency);
        }


        public async Task<ServiceResultInfo<AgencyResponseDto>> SaveAsync(AgencySaveRequestDto request, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | SaveAsync | AgencyId: {AgencyId}", request?.AgencyID);

            var validation = ValidateAgency(request);
            if (validation is not null)
                return ServiceResultInfo<AgencyResponseDto>.ErrorResult(validation);

            if (request!.AgencyID < 0)
                return ServiceResultInfo<AgencyResponseDto>.ErrorResult("Agency ID cannot be negative.");

            var isAdd = request.AgencyID == 0;
            var name = request.AgencyName.Trim();

            if (!isAdd)
            {
                var existing = await agencyRepository.GetByIdAsync(request.AgencyID, cancellationToken);
                if (existing is null || existing.Active != 1)
                    return ServiceResultInfo<AgencyResponseDto>.ErrorResult("Active agency not found.", HttpStatusCode.NotFound);
            }

            logger.LogInformation("STEP:[2] | SaveAsync | Checking duplicate Agency Name. AgencyId: {AgencyId}", request.AgencyID);

            if (await agencyRepository.ExistsByNameAsync(name, isAdd ? null : request.AgencyID, cancellationToken))
                return ServiceResultInfo<AgencyResponseDto>.ErrorResult("Agency Name already exists.", HttpStatusCode.Conflict);

            var agency = isAdd
                ? await agencyRepository.AddAsync(name, cancellationToken)
                : await agencyRepository.UpdateAsync(request.AgencyID, name, cancellationToken);

            if (agency is null)
                return ServiceResultInfo<AgencyResponseDto>.ErrorResult("Active agency not found.", HttpStatusCode.NotFound);

            logger.LogInformation("STEP:[3] | SaveAsync | Completed. AgencyId: {AgencyId}, Mode: {Mode}",
                agency.AgencyID, isAdd ? "Add" : "Update");

            return ServiceResultInfo<AgencyResponseDto>.SuccessResult(
                isAdd ? "Agency created successfully." : "Agency updated successfully.",
                agency, isAdd ? HttpStatusCode.Created : HttpStatusCode.OK);
        }


        public async Task<ServiceResultInfo<bool>> DeleteAsync(int agencyId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteAsync | AgencyId: {AgencyId}", agencyId);
            if (agencyId <= 0)
                return ServiceResultInfo<bool>.ErrorResult("A valid Agency ID is required.");

            var deleted = await agencyRepository.DeleteAsync(agencyId, cancellationToken);
            if (!deleted)
                return ServiceResultInfo<bool>.ErrorResult("Agency not found.", HttpStatusCode.NotFound);

            logger.LogInformation("STEP:[2] | DeleteAsync | Completed. AgencyId: {AgencyId}", agencyId);
            return ServiceResultInfo<bool>.SuccessResult("Agency deleted successfully.", true);
        }

        private static string? ValidateAgency(AgencySaveRequestDto? request)
        {
            if (request is null) return "Agency details are required.";
            if (string.IsNullOrWhiteSpace(request.AgencyName)) return "Agency Name is required.";
            if (request.AgencyName.Trim().Length > 500) return "Agency Name cannot exceed 500 characters.";
            return null;
        }
    }
}
