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
            // 1. Check whether the response has already started.
            if (httpContext.Response.HasStarted)
            {
                logger.LogWarning("Cannot handle exception because response has already started. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);

                return false;
            }

            // 2. Determine HTTP status code.
            var statusCode = exception switch
            {
                NotFoundException => HttpStatusCode.NotFound,
                ConflictException => HttpStatusCode.Conflict,
                BusinessException => HttpStatusCode.BadRequest,
                UnauthorizedAccessException => HttpStatusCode.Forbidden,
                _ => HttpStatusCode.InternalServerError
            };

            // 3. Log exception on the server.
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

            // 4. Prevent exposing internal exception details.
            var message = statusCode == HttpStatusCode.InternalServerError
                ? "An unexpected error occurred. Please try again later."
                : exception.Message;

            // 5. Create standard API error response.
            var result = ServiceResultInfo<object>.ErrorResult(message, statusCode);

            // 6. Set HTTP response.
            httpContext.Response.StatusCode = (int)statusCode;

            // 7. Write JSON response.
            await httpContext.Response.WriteAsJsonAsync(result, cancellationToken);

            return true;
        }
    }
}
