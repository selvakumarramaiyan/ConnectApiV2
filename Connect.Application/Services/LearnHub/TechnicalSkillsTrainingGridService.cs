using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.Common.Helpers;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Net;

namespace Connect.Application.Services.LearnHub;

public sealed class TechnicalSkillsTrainingGridService(
    ITechnicalSkillsTrainingGridRepository repository,
    ILogger<TechnicalSkillsTrainingGridService> logger)
    : ITechnicalSkillsTrainingGridService
{
    public async Task<ServiceResultInfo<PagedResponseDto<T>>> GetGridAsync<T>(
        string gridType,
        TechnicalSkillsTrainingGridRequestDto request,
        int actorUserId,
        bool canManage,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[2] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Grid: {Grid} | Page: {Page} | PageSize: {PageSize}",
            actorUserId, traceId, gridType, request.Page, request.PageSize);

        if (gridType is not ("PROCESS" or "MODULE"))
            return ServiceResultInfo<PagedResponseDto<T>>.ErrorResult(
                "Invalid grid type.",
                HttpStatusCode.BadRequest);

        if (gridType == "PROCESS" && request.ProcessId.HasValue)
            return ServiceResultInfo<PagedResponseDto<T>>.ErrorResult(
                "ProcessId applies only to the module grid.",
                HttpStatusCode.BadRequest);

        request.Search = string.IsNullOrWhiteSpace(request.Search)
            ? null
            : request.Search.Trim();

        request.SortBy = (request.SortBy ?? "Training")
            .Trim().ToUpperInvariant();

        request.SortDirection = (request.SortDirection ?? "ASC")
            .Trim().ToUpperInvariant();

        if (request.SortBy is not ("VID" or "TRAINING" or "ACTIVE") &&
            !(gridType == "MODULE" && request.SortBy == "PROCESSNAME"))
            return ServiceResultInfo<PagedResponseDto<T>>.ErrorResult(
                "Invalid sort column.",
                HttpStatusCode.BadRequest);

        if (request.SortDirection is not ("ASC" or "DESC"))
            return ServiceResultInfo<PagedResponseDto<T>>.ErrorResult(
                "Use ASC or DESC.",
                HttpStatusCode.BadRequest);

        return await ServiceExecutionHelper
            .ExecuteServiceCallAsync<PagedResponseDto<T>>(
                dbCall: ct => repository.GetGridAsync<T>(
                    gridType, request, actorUserId, ct),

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

                    return ServiceResultInfo<PagedResponseDto<T>>
                        .SuccessResult(
                            "Technical Skills grid retrieved successfully.",
                            data);
                },

                logger: logger,
                operationName: nameof(GetGridAsync),

                logContext: new
                {
                    actorUserId,
                    traceId,
                    gridType,
                    request.Page,
                    request.PageSize,
                    request.ProcessId,
                    request.Active
                },

                cancellationToken: cancellationToken);
    }
}