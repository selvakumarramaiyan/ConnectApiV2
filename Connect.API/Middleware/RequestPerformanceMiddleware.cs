using System.Diagnostics;

namespace Connect.API.Middleware
{
    public class RequestPerformanceMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestPerformanceMiddleware> _logger;

        public RequestPerformanceMiddleware(
            RequestDelegate next,
            ILogger<RequestPerformanceMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "Incoming Request: {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                var elapsed = stopwatch.ElapsedMilliseconds;

                if (elapsed >= 1000)
                {
                    _logger.LogWarning(
                        "Slow Request: {Method} {Path} | Status: {StatusCode} | Duration: {ElapsedMilliseconds} ms",
                        context.Request.Method,
                        context.Request.Path,
                        context.Response.StatusCode,
                        elapsed);
                }
                else
                {
                    _logger.LogInformation(
                        "Request: {Method} {Path} | Status: {StatusCode} | Duration: {ElapsedMilliseconds} ms",
                        context.Request.Method,
                        context.Request.Path,
                        context.Response.StatusCode,
                        elapsed);
                }
            }
        }
    }
}
