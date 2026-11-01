using Serilog.Core;
using Serilog.Events;

namespace Connect.API.Middleware
{
    /// <summary>
    /// Adds the current request's TraceIdentifier as "TraceId" to every log event.
    /// Registered once in the Serilog config: no middleware and no changes to log calls.
    /// Events logged outside a request (startup, shutdown) get no TraceId.
    /// </summary>
    public sealed class TraceIdEnricher : ILogEventEnricher
    {
        // HttpContextAccessor keeps the current context in a static AsyncLocal,
        // so a new instance reads the same HttpContext as the one registered in DI.
        private readonly IHttpContextAccessor _accessor = new HttpContextAccessor();

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var traceId = _accessor.HttpContext?.TraceIdentifier;

            if (!string.IsNullOrEmpty(traceId))
                logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("TraceId", traceId));
        }
    }
}
