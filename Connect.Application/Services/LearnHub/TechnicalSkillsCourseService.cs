using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Course = Connect.Application.DTOs.Responses.LearnHub.TechnicalSkillsCourseDetailsResponseDto;

namespace Connect.Application.Services.LearnHub;

public sealed class TechnicalSkillsCourseService(
    ITechnicalSkillsCourseRepository repository,
    ILogger<TechnicalSkillsCourseService> logger) : ITechnicalSkillsCourseService
{
    private const int SuperAdmin = 500;
    private const int LmsAdmin = 507;
    private const string AccessDenied = "Course management access required.";

    public Task<ServiceResultInfo<Course>> GetByIdAsync(
        int vId, int actorUserId, int roleId, CancellationToken cancellationToken) =>
        RunAsync<Course>(nameof(GetByIdAsync), actorUserId, roleId, vId, null,
            async ct => await repository.GetByIdAsync(vId, actorUserId, roleId, ct)
                ?? throw new KeyNotFoundException(),
            course => ServiceResultInfo<Course>.SuccessResult("Course retrieved successfully.", course),
            cancellationToken);

    public Task<ServiceResultInfo<Course>> CreateAsync(
        TechnicalSkillsCourseRequestDto request, int actorUserId, int roleId,
        CancellationToken cancellationToken) =>
        RunAsync<Course>(nameof(CreateAsync), actorUserId, roleId, null, request?.ProcessId,
            async ct =>
            {
                ValidateCourse(request);
                var id = await repository.CreateAsync(request, actorUserId, roleId, ct);
                try
                {
                    return await repository.GetByIdAsync(id, actorUserId, roleId, ct)
                        ?? throw new KeyNotFoundException();
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // The insert has committed. Do not repeat it if the details query failed.
                    logger.LogWarning(
                        "STEP:[4] | CreateAsync | Details unavailable | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId} | ErrorType: {ErrorType}",
                        actorUserId, Activity.Current?.TraceId.ToString(), id, ex.GetType().Name);
                    throw new CourseReadBackException(id, ex);
                }
            },
            course => ServiceResultInfo<Course>.SuccessResult(
                "Course created successfully.", course, HttpStatusCode.Created),
            cancellationToken);

    public Task<ServiceResultInfo<bool>> DeleteAsync(
        int vId, int actorUserId, int roleId, CancellationToken cancellationToken) =>
        RunAsync<bool>(nameof(DeleteAsync), actorUserId, roleId, vId, null,
            ct => repository.DeleteAsync(vId, actorUserId, roleId, ct),
            deleted => deleted
                ? ServiceResultInfo<bool>.SuccessResult("Course deactivated successfully.", true)
                : ServiceResultInfo<bool>.ErrorResult("Active course not found.", HttpStatusCode.NotFound),
            cancellationToken);

    private static void ValidateCourse(TechnicalSkillsCourseRequestDto request)
    {
        if (request is null || !Validator.TryValidateObject(request, new ValidationContext(request), null, true))
            throw new ValidationException("Check the course title, video ID and selected hierarchy.");
        if (request.SubmoduleVId.HasValue && !request.ModuleVId.HasValue)
            throw new ValidationException("Select a module for the submodule.");
        if (request.SubmoduleVId.HasValue && string.IsNullOrWhiteSpace(request.Description))
            throw new ValidationException("A description is required for a submodule video.");
    }

    private async Task<ServiceResultInfo<T>> RunAsync<T>(
        string operation, int actorUserId, int roleId, int? vId, int? processId,
        Func<CancellationToken, Task<T>> dbCall, Func<T, ServiceResultInfo<T>> resultHandler,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var traceId = Activity.Current?.TraceId.ToString();
        logger.LogInformation(
            "STEP:[2] | {Operation} | ActorUserId: {ActorUserId} | TraceId: {TraceId} | RoleId: {RoleId} | VId: {VId} | ProcessId: {ProcessId}",
            operation, actorUserId, traceId, roleId, vId, processId);

        ServiceResultInfo<T> result;
        try
        {
            if (actorUserId <= 0)
                result = ServiceResultInfo<T>.ErrorResult("Authentication required.", HttpStatusCode.Unauthorized);
            else if (roleId is not (SuperAdmin or LmsAdmin))
                result = ServiceResultInfo<T>.ErrorResult(AccessDenied, HttpStatusCode.Forbidden);
            else if (vId is <= 0)
                result = ServiceResultInfo<T>.ErrorResult("A positive course ID is required.");
            else
                result = await ServiceExecutionHelper.ExecuteServiceCallAsync<T>(
                    dbCall, resultHandler, logger, operation,
                    new { actorUserId, roleId, traceId, vId, processId }, cancellationToken);
        }
        catch (UnauthorizedAccessException)
        {
            result = ServiceResultInfo<T>.ErrorResult(AccessDenied, HttpStatusCode.Forbidden);
        }
        catch (ValidationException ex)
        {
            result = ServiceResultInfo<T>.ErrorResult(ex.Message);
        }
        catch (KeyNotFoundException)
        {
            result = ServiceResultInfo<T>.ErrorResult(
                operation == nameof(CreateAsync) ? "An active parent was not found." : "Course not found.",
                HttpStatusCode.NotFound);
        }
        catch (CourseReadBackException ex)
        {
            result = ServiceResultInfo<T>.ErrorResult(
                $"Course {ex.CourseId} was created. Refresh the grid before submitting again.",
                HttpStatusCode.InternalServerError);
        }

        logger.Log(result.Success ? LogLevel.Information : LogLevel.Warning,
            "STEP:[5] | {Operation} | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
            operation, actorUserId, traceId, (int)result.StatusCode);
        return result;
    }

    private sealed class CourseReadBackException(int id, Exception inner)
        : Exception("Created course could not be retrieved.", inner)
    {
        public int CourseId { get; } = id;
    }
}
