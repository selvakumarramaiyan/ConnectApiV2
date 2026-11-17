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
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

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
