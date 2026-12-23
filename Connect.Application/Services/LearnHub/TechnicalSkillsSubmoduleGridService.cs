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

public sealed class TechnicalSkillsSubmoduleGridService(
    ITechnicalSkillsSubmoduleGridRepository repository,
    ILogger<TechnicalSkillsSubmoduleGridService> logger)
    : ITechnicalSkillsSubmoduleGridService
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
                    if (!canManage)
                    {
                        data.Actions = data.Actions?
                            .Where(a => a.Method == "viewRecord")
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
}