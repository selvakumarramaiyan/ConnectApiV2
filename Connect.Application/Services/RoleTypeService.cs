using AutoMapper;
using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Connect.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services
{
    public class RoleTypeService(IRoleTypeRepository repository,
      IUnitOfWork unitOfWork, IMapper mapper, ILogger<RoleTypeService> logger) : IRoleTypeService
    {
        public async Task<ServiceResultInfo<RoleTypeSaveResponseDto>> UpsertAsync(RoleTypeRequestDto request, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

            bool isCreated = request.RoleId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. RoleId: {RoleId}, IsCreated: {IsCreated}",
                operationName, request.RoleId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var name = request.RoleName.Trim();

                    if (await repository.ExistsByNameAsync(name, isCreated ? null : request.RoleId, ct))
                    {
                        return new RoleTypeSaveResponseDto { IsDuplicate = true };
                    }

                    RoleType? role;

                    if (isCreated)
                    {
                        role = mapper.Map<RoleType>(request);

                        await repository.AddAsync(role, ct);

                        logger.LogInformation("STEP:[2] | {Operation} | New role type tracked.", operationName);
                    }
                    else
                    {
                        role = await repository.GetTrackedByIdAsync(request.RoleId, activeOnly: false, ct);

                        if (role is null)
                        {
                            return new RoleTypeSaveResponseDto { RoleId = 0 };
                        }

                        mapper.Map(request, role);

                        logger.LogInformation("STEP:[2] | {Operation} | Existing role type updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. RoleId: {RoleId}, AffectedRows: {AffectedRows}",
                        operationName, role.RoleId, affectedRows);

                    return new RoleTypeSaveResponseDto { RoleId = role.RoleId, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.IsDuplicate)
                    {
                        return ServiceResultInfo<RoleTypeSaveResponseDto>
                            .ErrorResult("Role already exists.", HttpStatusCode.Conflict);
                    }

                    if (data.RoleId <= 0)
                    {
                        return ServiceResultInfo<RoleTypeSaveResponseDto>
                            .ErrorResult("Role not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<RoleTypeSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Role created successfully." : "Role updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { request.RoleId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<PagedResponseDto<RoleTypeResponseDto>>> GetGridAsync(int page = 1, 
            int pageSize = 10, string? search = null, string? sortBy = "RoleName", string? sortDirection = "asc", 
            bool? active = true, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[2] | GetGridAsync | Role types grid request received. " +
                "Page: {Page}, PageSize: {PageSize}, HasSearch: {HasSearch}, " +
                "SortBy: {SortBy}, SortDirection: {SortDirection}, Active: {Active}",
                page, pageSize, !string.IsNullOrWhiteSpace(search),
                sortBy, sortDirection, active);

            if (page < 1)
            {
                logger.LogWarning("STEP:[3] | GetGridAsync | Invalid page number. Page: {Page}", page);

                return ServiceResultInfo<PagedResponseDto<RoleTypeResponseDto>>
                    .ErrorResult( "Page must be greater than zero.", HttpStatusCode.BadRequest);
            }

            if (pageSize < 1)
            {
                logger.LogWarning("STEP:[4] | GetGridAsync | Invalid page size. PageSize: {PageSize}", pageSize);

                return ServiceResultInfo<PagedResponseDto<RoleTypeResponseDto>>
                    .ErrorResult("Page size must be between 1 and 200.", HttpStatusCode.BadRequest);
            }

            sortDirection = string.IsNullOrWhiteSpace(sortDirection) ? "asc" : sortDirection.Trim();

            if (!string.IsNullOrWhiteSpace(sortDirection) &&
                !sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
                !sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
            {
                logger.LogWarning("STEP:[5] | GetGridAsync | Invalid sort direction. " +
                    "SortDirection: {SortDirection}", sortDirection);

                return ServiceResultInfo<PagedResponseDto<RoleTypeResponseDto>>
                    .ErrorResult("Sort direction must be 'asc' or 'desc'.", HttpStatusCode.BadRequest);
            }

            var response = await repository.GetGridAsync(page, pageSize, search,
                sortBy, sortDirection, active, cancellationToken);

            logger.LogInformation("STEP:[10] | GetGridAsync | Role types retrieved. ");

            logger.LogInformation("STEP:[11] | GetGridAsync | Response prepared successfully. " +
                "ReturnedCount: {ReturnedCount}, TotalPages: {TotalPages}",
                response.Items.Count(), response.TotalPages);

            return ServiceResultInfo<PagedResponseDto<RoleTypeResponseDto>>
                .SuccessResult("Role types retrieved successfully.", response, HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<List<RoleTypeResponseDto>>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetAllAsync(includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<RoleTypeResponseDto>>
                    .SuccessResult("Roles retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetAllAsync),
                logContext: new { IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<RoleTypeResponseDto>> GetByIdAsync(int roleId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<RoleTypeResponseDto>(
                dbCall: ct => (repository.GetByIdAsync(roleId, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<RoleTypeResponseDto>
                            .ErrorResult("Role not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<RoleTypeResponseDto>
                        .SuccessResult("Role retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetByIdAsync),
                logContext: new { RoleId = roleId },
                cancellationToken: cancellationToken);
        }
       
        public async Task<ServiceResultInfo<RoleTypeDeleteResponseDto>> DeleteAsync(int roleId, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var role = await repository.GetTrackedByIdAsync(roleId, activeOnly: true, ct);

                    if (role is null)
                    {
                        return new RoleTypeDeleteResponseDto { RoleId = 0 };
                    }

                    // Soft delete
                    role.Active = 0;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | Role type deactivated. RoleId: {RoleId}, AffectedRows: {AffectedRows}",
                        operationName, role.RoleId, affectedRows);

                    return new RoleTypeDeleteResponseDto { RoleId = role.RoleId };
                },
                resultHandler: data =>
                {
                    if (data.RoleId <= 0)
                    {
                        return ServiceResultInfo<RoleTypeDeleteResponseDto>
                            .ErrorResult("Role not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<RoleTypeDeleteResponseDto>
                        .SuccessResult("Role deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { RoleId = roleId },
                cancellationToken: cancellationToken);
        }

    }
}
