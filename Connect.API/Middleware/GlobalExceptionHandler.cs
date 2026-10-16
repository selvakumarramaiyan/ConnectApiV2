using Connect.Application.Common.Exceptions;
using Connect.Application.Common.Models;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;

namespace Connect.API.Middleware
{
    public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // 1. Response already started
            if (httpContext.Response.HasStarted)
            {
                logger.LogWarning("Cannot handle exception because response has already started. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);

                return false;
            }

            // 2. Handle client cancellation separately
            if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                logger.LogInformation("HTTP request cancelled by client. Path: {Path}, TraceId: {TraceId}",
                    httpContext.Request.Path, httpContext.TraceIdentifier);

                return true;
            }

            // 3. Determine HTTP status code
            var statusCode = exception switch
            {
                NotFoundException => HttpStatusCode.NotFound,
                ConflictException => HttpStatusCode.Conflict,
                BusinessException => HttpStatusCode.BadRequest,
                UnauthorizedAccessException => HttpStatusCode.Forbidden,
                _ => HttpStatusCode.InternalServerError
            };

            // 4. Log application exceptions
            if (statusCode == HttpStatusCode.InternalServerError)
            {
                logger.LogError(exception, "Unhandled exception. Path: {Path}, TraceId: {TraceId}",
                    httpContext.Request.Path, httpContext.TraceIdentifier);
            }
            else
            {
                logger.LogWarning(exception, "Application exception. Path: {Path}, TraceId: {TraceId}",
                    httpContext.Request.Path, httpContext.TraceIdentifier);
            }

            // 5. Prevent exposing internal exception details
            var message = statusCode == HttpStatusCode.InternalServerError
                ? "An unexpected error occurred. Please try again later."
                : exception.Message;

            // 6. Create standard API error response
            var result = ServiceResultInfo<object>.ErrorResult(message, statusCode);

            // 7. Set response status and content type
            httpContext.Response.StatusCode = (int)statusCode;
            httpContext.Response.ContentType = "application/json";

            // 8. Return standardized JSON response
            await httpContext.Response.WriteAsJsonAsync(result, cancellationToken);

            return true;
        }
    }
}
