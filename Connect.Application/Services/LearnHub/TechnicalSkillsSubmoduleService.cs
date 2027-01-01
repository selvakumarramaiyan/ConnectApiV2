using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Net;

namespace Connect.Application.Services.LearnHub;

public sealed class TechnicalSkillsSubmoduleService(
    ITechnicalSkillsSubmoduleRepository repository,
    ITechnicalSkillsProcessRepository processRepository,
    ILogger<TechnicalSkillsSubmoduleService> logger)
    : ITechnicalSkillsSubmoduleService
{
    public async Task<ServiceResultInfo<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>>
        GetGridAsync(
            TechnicalSkillsSubmoduleGridRequestDto request,
            int actorUserId,
            bool canManage,
            CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[2] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Page: {Page} | PageSize: {PageSize} | ProcessId: {ProcessId} | ModuleVId: {ModuleVId}",
            actorUserId, traceId, request.Page, request.PageSize,
            request.ProcessId, request.ModuleVId);

        request.Search = string.IsNullOrWhiteSpace(request.Search)
            ? null
            : request.Search.Trim();

        request.SortBy = (request.SortBy ?? "VId")
            .Trim().ToUpperInvariant();

        request.SortDirection = (request.SortDirection ?? "ASC")
            .Trim().ToUpperInvariant();

        if (request.SortBy is not
            ("VID" or "PROCESSNAME" or "MODULENAME"
            or "SUBMODULENAME" or "ACTIVE"))
        {
            return ServiceResultInfo<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>
                .ErrorResult(
                    "Invalid sort column.",
                    HttpStatusCode.BadRequest);
        }

        if (request.SortDirection is not ("ASC" or "DESC"))
        {
            return ServiceResultInfo<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>
                .ErrorResult(
                    "Use ASC or DESC.",
                    HttpStatusCode.BadRequest);
        }

        return await ServiceExecutionHelper
            .ExecuteServiceCallAsync<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>(
                dbCall: ct => repository.GetGridAsync(
                    request, actorUserId, ct),

                resultHandler: data =>
                {
                    // Retain View and Active status badge for users without management permissions.
                    if (!canManage)
                    {
                        data.Actions = data.Actions?
                            .Where(a => a.Method == "viewRecord" ||
                                (a.Type == "badge" && a.FieldName == "active"))
                            .ToList() ?? new List<GridActionDto>();
                    }

                    return ServiceResultInfo<PagedResponseDto<TechnicalSkillsSubmoduleResponseDto>>
                        .SuccessResult(
                            "Technical Skills submodule grid retrieved successfully.",
                            data);
                },

                logger: logger,
                operationName: nameof(GetGridAsync),

                logContext: new
                {
                    actorUserId,
                    traceId,
                    request.Page,
                    request.PageSize,
                    request.ProcessId,
                    request.ModuleVId,
                    request.Active
                },

                cancellationToken: cancellationToken);
    }

    public async Task<ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>> GetByIdAsync(
        int vId, int actorUserId, CancellationToken cancellationToken)
    {
        if (vId <= 0)
            return ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.ErrorResult("A positive submodule ID is required.");

        var row = await repository.GetByIdAsync(vId, actorUserId, cancellationToken);
        return row is null
            ? ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.ErrorResult("Submodule not found.", HttpStatusCode.NotFound)
            : ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.SuccessResult("Submodule retrieved successfully.", row);
    }

    public async Task<ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>> SaveAsync(
    TechnicalSkillsSubmoduleRequestDto request,
    int actorUserId,
    CancellationToken cancellationToken)
    {
        request.Training = request.Training.Trim();

        var create = request.VId == 0;

        return await ServiceExecutionHelper
            .ExecuteServiceCallAsync<TechnicalSkillsSubmoduleResponseDto>(
                dbCall: async ct =>
                    await repository.SaveAsync(request, actorUserId, ct)
                    ?? new TechnicalSkillsSubmoduleResponseDto(),

                resultHandler: row =>
                {
                    if (row.VId <= 0)
                        return ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>
                            .ErrorResult(
                                create
                                    ? "Active process or module not found for the selected hierarchy."
                                    : "Active process, module or submodule not found for the selected hierarchy.",
                                HttpStatusCode.NotFound);

                    return ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>
                        .SuccessResult(
                            create
                                ? "Submodule created successfully."
                                : "Submodule renamed successfully.",
                            row,
                            create
                                ? HttpStatusCode.Created
                                : HttpStatusCode.OK);
                },

                logger: logger,
                operationName: nameof(SaveAsync),
                logContext: new
                {
                    actorUserId,
                    request.VId,
                    request.ProcessId,
                    request.ModuleVId,
                    traceId = Activity.Current?.TraceId.ToString()
                },
                cancellationToken: cancellationToken);
    }

    public async Task<ServiceResultInfo<bool>> DeleteAsync(
        int vId, int actorUserId, CancellationToken cancellationToken)
    {
        if (vId <= 0)
            return ServiceResultInfo<bool>.ErrorResult("A positive submodule ID is required.");

        return await ServiceExecutionHelper.ExecuteServiceCallAsync<bool>(
            dbCall: ct => processRepository.DeleteHierarchyAsync("SUBMODULE", vId, ct),
            resultHandler: deleted => deleted
                ? ServiceResultInfo<bool>.SuccessResult("Submodule deactivated successfully.", true)
                : ServiceResultInfo<bool>.ErrorResult("Active submodule not found.", HttpStatusCode.NotFound),
            logger: logger,
            operationName: nameof(DeleteAsync),
            logContext: new { actorUserId, vId, traceId = Activity.Current?.TraceId.ToString() },
            cancellationToken: cancellationToken);
    }
}
