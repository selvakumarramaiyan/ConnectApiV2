using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using CoursePage = Connect.Application.DTOs.Responses.PagedResponseDto<Connect.Application.DTOs.Responses.LearnHub.TechnicalSkillsCourseResponseDto>;

namespace Connect.Application.Services.LearnHub;

public sealed class TechnicalSkillsCourseGridService(
    ITechnicalSkillsCourseGridRepository repository,
    ILogger<TechnicalSkillsCourseGridService> logger) : ITechnicalSkillsCourseGridService
{
    private const int SuperAdmin = 500;
    private const int LmsAdmin = 507;

    public async Task<ServiceResultInfo<CoursePage>> GetGridAsync(
        TechnicalSkillsCourseGridRequestDto request,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var traceId = Activity.Current?.TraceId.ToString();
        logger.LogInformation(
            "STEP:[2] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | RoleId: {RoleId} | ProcessId: {ProcessId} | ModuleVId: {ModuleVId} | SubmoduleVId: {SubmoduleVId}",
            actorUserId, traceId, roleId, request?.ProcessId, request?.ModuleVId, request?.SubmoduleVId);

        ServiceResultInfo<CoursePage> Finish(ServiceResultInfo<CoursePage> result)
        {
            logger.Log(result.Success ? LogLevel.Information : LogLevel.Warning,
                "STEP:[5] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
                actorUserId, traceId, (int)result.StatusCode);
            return result;
        }

        if (actorUserId <= 0)
            return Finish(ServiceResultInfo<CoursePage>.ErrorResult("Authentication required.", HttpStatusCode.Unauthorized));
        if (roleId is not (SuperAdmin or LmsAdmin))
            return Finish(ServiceResultInfo<CoursePage>.ErrorResult("Course management access required.", HttpStatusCode.Forbidden));

        if (request is null || !Validator.TryValidateObject(request, new ValidationContext(request), null, true))
            return Finish(ServiceResultInfo<CoursePage>.ErrorResult("Invalid course grid parameters."));

        request.Search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim();
        request.SortBy = (request.SortBy ?? "OrderId").Trim().ToUpperInvariant();
        request.SortDirection = (request.SortDirection ?? "ASC").Trim().ToUpperInvariant();

        if (request.SortBy is not ("VID" or "PROCESSNAME" or "MODULENAME" or "SUBMODULENAME"
            or "TRAINING" or "VIDEOID" or "ORDERID" or "ACTIVE"))
            return Finish(ServiceResultInfo<CoursePage>.ErrorResult("Invalid course sort column."));
        if (request.SortDirection is not ("ASC" or "DESC"))
            return Finish(ServiceResultInfo<CoursePage>.ErrorResult("Use ASC or DESC."));

        try
        {
            var result = await ServiceExecutionHelper.ExecuteServiceCallAsync<CoursePage>(
                dbCall: ct => repository.GetGridAsync(request, actorUserId, roleId, ct),
                resultHandler: page => ServiceResultInfo<CoursePage>.SuccessResult(
                    "Technical Skills courses retrieved successfully.", page),
                logger: logger,
                operationName: nameof(GetGridAsync),
                logContext: new { actorUserId, roleId, traceId, request.Page, request.PageSize,
                    request.Active, request.CourseStatus, request.SortBy, request.SortDirection },
                cancellationToken: cancellationToken);
            return Finish(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Finish(ServiceResultInfo<CoursePage>.ErrorResult("Course management access required.", HttpStatusCode.Forbidden));
        }
    }
}
