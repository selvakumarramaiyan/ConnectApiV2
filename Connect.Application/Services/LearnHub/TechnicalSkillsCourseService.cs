using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Course = Connect.Application.DTOs.Responses.LearnHub.TechnicalSkillsCourseDetailsResponseDto;
using CoursePage = Connect.Application.DTOs.Responses.PagedResponseDto<Connect.Application.DTOs.Responses.LearnHub.TechnicalSkillsCourseResponseDto>;

namespace Connect.Application.Services.LearnHub;

public sealed class TechnicalSkillsCourseService(
    ITechnicalSkillsCourseRepository repository,
    ILogger<TechnicalSkillsCourseService> logger) : ITechnicalSkillsCourseService
{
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
            actorUserId, traceId, roleId, request.ProcessId, request.ModuleVId, request.SubmoduleVId);

        if (actorUserId <= 0)
            return ServiceResultInfo<CoursePage>.ErrorResult("Authentication required.", HttpStatusCode.Unauthorized);
        if (roleId is not (500 or 507))
            return ServiceResultInfo<CoursePage>.ErrorResult("Course management access required.", HttpStatusCode.Forbidden);

        request.Search = request.Search?.Trim();
        request.SortBy = (request.SortBy ?? "OrderId").Trim().ToUpperInvariant();
        request.SortDirection = (request.SortDirection ?? "ASC").Trim().ToUpperInvariant();

        if (request.SortBy is not ("VID" or "PROCESSNAME" or "MODULENAME" or "SUBMODULENAME"
            or "TRAINING" or "VIDEOID" or "ORDERID" or "ACTIVE"))
            return ServiceResultInfo<CoursePage>.ErrorResult("Invalid course sort column.");
        if (request.SortDirection is not ("ASC" or "DESC"))
            return ServiceResultInfo<CoursePage>.ErrorResult("Use ASC or DESC.");

        return await ServiceExecutionHelper.ExecuteServiceCallAsync<CoursePage>(
            dbCall: ct => repository.GetGridAsync(request, actorUserId, roleId, ct),
            resultHandler: page => ServiceResultInfo<CoursePage>.SuccessResult(
                "Technical Skills courses retrieved successfully.", page),
            logger: logger,
            operationName: nameof(GetGridAsync),
            logContext: new { actorUserId, roleId, traceId, request.Page, request.PageSize },
            cancellationToken: cancellationToken);
    }

    public async Task<ServiceResultInfo<Course>> GetByIdAsync(
        int vId, int actorUserId, int roleId, CancellationToken cancellationToken)
    {
        if (vId <= 0)
            return ServiceResultInfo<Course>.ErrorResult("A positive course ID is required.");

        var course = await repository.GetByIdAsync(vId, actorUserId, roleId, cancellationToken);
        return course is null
            ? ServiceResultInfo<Course>.ErrorResult("Course not found.", HttpStatusCode.NotFound)
            : ServiceResultInfo<Course>.SuccessResult("Course retrieved successfully.", course);
    }

    public async Task<ServiceResultInfo<Course>> CreateAsync(
        TechnicalSkillsCourseRequestDto request, int actorUserId, int roleId,
        CancellationToken cancellationToken)
    {
        if (request.SubmoduleVId.HasValue && !request.ModuleVId.HasValue)
            return ServiceResultInfo<Course>.ErrorResult("Select a module for the submodule.");
        if (!request.IsVideo)
        {
            request.VideoId = null;
            request.Description = null;
            request.IsFirstVideo = false;
        }

        logger.LogInformation(
            "STEP:[2] | CreateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | ProcessId: {ProcessId}",
            actorUserId, Activity.Current?.TraceId.ToString(), request.ProcessId);

        var id = await repository.CreateAsync(request, actorUserId, roleId, cancellationToken);
        if (id == -1)
            return ServiceResultInfo<Course>.ErrorResult("A first video already exists for the selected submodule.", HttpStatusCode.Conflict);
        var course = await repository.GetByIdAsync( id, actorUserId, roleId, cancellationToken, includeNonVideo: !request.IsVideo);
        if (course is null)
            return ServiceResultInfo<Course>.ErrorResult(
                $"Course {id} was created. Refresh the grid before submitting again.", HttpStatusCode.InternalServerError);

        return ServiceResultInfo<Course>.SuccessResult("Course created successfully.", course, HttpStatusCode.Created);
    }

    public async Task<ServiceResultInfo<bool>> DeleteAsync(
        int vId, int actorUserId, int roleId, CancellationToken cancellationToken)
    {
        if (vId <= 0)
            return ServiceResultInfo<bool>.ErrorResult("A positive course ID is required.");

        return await ServiceExecutionHelper.ExecuteServiceCallAsync<bool>(
            dbCall: ct => repository.DeleteAsync(vId, actorUserId, roleId, ct),
            resultHandler: deleted => deleted
                ? ServiceResultInfo<bool>.SuccessResult("Course deactivated successfully.", true)
                : ServiceResultInfo<bool>.ErrorResult("Active course not found.", HttpStatusCode.NotFound),
            logger: logger,
            operationName: nameof(DeleteAsync),
            logContext: new { actorUserId, roleId, vId, traceId = Activity.Current?.TraceId.ToString() },
            cancellationToken: cancellationToken);
    }
}
