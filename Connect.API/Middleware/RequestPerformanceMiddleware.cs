using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Connect.API.Middleware
{
    public class RequestPerformanceMiddleware
    {
        private const int MaxValueLength = 100;       // per query / route value
        private const int MaxTotalLength = 500;       // whole query / route string
        private const int MaxBodyBytes = 8 * 1024;    // bodies larger than this are not read
        private const int MaxBodyLogLength = 1000;    // logged body text is cut at this length

        // Any key (query, route or JSON field) containing one of these fragments is masked as ***.
        private static readonly string[] SensitiveFragments =
            ["pass", "pwd", "otp", "token", "secret", "apikey", "authorization", "signature", "cvv", "card", "aadhaar"];

        private readonly RequestDelegate _next;
        private readonly ILogger<RequestPerformanceMiddleware> _logger;
        private readonly bool _logBody;

        public RequestPerformanceMiddleware(RequestDelegate next, ILogger<RequestPerformanceMiddleware> logger,IConfiguration configuration)
        {
            _next = next;
            _logger = logger;

            // Off unless explicitly enabled, e.g. in appsettings.Development.json:
            // "RequestLogging": { "LogBody": true }
            _logBody = configuration.GetValue<bool>("RequestLogging:LogBody");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            var queryString = FormatQuery(context.Request.Query);
            var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "-";

            _logger.LogInformation(
                "Incoming Request: {Method} {Path}{QueryString} | IP: {ClientIp}",
                context.Request.Method,
                context.Request.Path,
                queryString,
                clientIp);

            if (_logBody)
            {
                var body = await ReadMaskedBodyAsync(context.Request);
                if (body is not null)
                {
                    _logger.LogInformation(
                        "Request Body: {Method} {Path} | {Body}",
                        context.Request.Method,
                        context.Request.Path,
                        body);
                }
            }

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                var elapsed = stopwatch.ElapsedMilliseconds;

                // Route values (e.g. id=5) are available once the endpoint has been matched.
                var route = FormatRoute(context.Request.RouteValues);

                if (elapsed >= 1000)
                {
                    _logger.LogWarning(
                        "Slow Request: {Method} {Path}{QueryString} | Route: {Route} | Status: {StatusCode} | Duration: {ElapsedMilliseconds} ms",
                        context.Request.Method,
                        context.Request.Path,
                        queryString,
                        route,
                        context.Response.StatusCode,
                        elapsed);
                }
                else
                {
                    _logger.LogInformation(
                        "Request: {Method} {Path}{QueryString} | Route: {Route} | Status: {StatusCode} | Duration: {ElapsedMilliseconds} ms",
                        context.Request.Method,
                        context.Request.Path,
                        queryString,
                        route,
                        context.Response.StatusCode,
                        elapsed);
                }
            }
        }

        // JSON bodies only, small bodies only, sensitive fields masked. Returns null when there is nothing to log.
        private static async Task<string?> ReadMaskedBodyAsync(HttpRequest request)
        {
            var hasBodyMethod = HttpMethods.IsPost(request.Method) || HttpMethods.IsPut(request.Method)
                             || HttpMethods.IsPatch(request.Method) || HttpMethods.IsDelete(request.Method);

            if (!hasBodyMethod)
                return null;

            if (request.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) != true)
                return null;

            if (request.ContentLength is null or 0)
                return null;

            if (request.ContentLength > MaxBodyBytes)
                return "[body too large, not logged]";

            request.EnableBuffering();   // lets the framework read the body again afterwards

            try
            {
                using var reader = new StreamReader(
                    request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false,
                    bufferSize: 1024, leaveOpen: true);

                var text = await reader.ReadToEndAsync();

                var node = JsonNode.Parse(text);
                Mask(node);

                var json = node?.ToJsonString() ?? "null";
                return json.Length > MaxBodyLogLength ? json[..MaxBodyLogLength] + "..." : json;
            }
            catch (JsonException)
            {
                // Never log raw text we could not parse and mask.
                return "[invalid JSON, not logged]";
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return "[body not readable]";
            }
            finally
            {
                request.Body.Position = 0;
            }
        }

        // Replaces the value of every sensitive field (at any depth) with ***.
        private static void Mask(JsonNode? node)
        {
            switch (node)
            {
                case JsonObject obj:
                    foreach (var key in obj.Select(p => p.Key).ToList())
                    {
                        if (IsSensitive(key)) obj[key] = "***";
                        else Mask(obj[key]);
                    }
                    break;

                case JsonArray array:
                    foreach (var item in array)
                        Mask(item);
                    break;
            }
        }

        // "?a=1&b=***"  (empty string when there is no query)
        private static string FormatQuery(IQueryCollection query)
        {
            if (query.Count == 0)
                return string.Empty;

            var sb = new StringBuilder("?");
            foreach (var (key, values) in query)
            {
                if (sb.Length > 1) sb.Append('&');
                sb.Append(Clean(key)).Append('=')
                  .Append(IsSensitive(key) ? "***" : Clean(values.ToString()));

                if (sb.Length >= MaxTotalLength)
                {
                    sb.Append("...");
                    break;
                }
            }
            return sb.ToString();
        }

        // "id=5, tenant=abc"  ("-" when there are none)
        private static string FormatRoute(RouteValueDictionary routeValues)
        {
            var sb = new StringBuilder();
            foreach (var (key, value) in routeValues)
            {
                // controller / action are already visible in the path
                if (key is "controller" or "action") continue;

                if (sb.Length > 0) sb.Append(", ");
                sb.Append(Clean(key)).Append('=')
                  .Append(IsSensitive(key) ? "***" : Clean(value?.ToString() ?? string.Empty));

                if (sb.Length >= MaxTotalLength)
                {
                    sb.Append("...");
                    break;
                }
            }
            return sb.Length == 0 ? "-" : sb.ToString();
        }

        private static bool IsSensitive(string key) =>
            SensitiveFragments.Any(f => key.Contains(f, StringComparison.OrdinalIgnoreCase));

        // Strip line breaks (prevents forged log lines) and cap the length.
        private static string Clean(string value)
        {
            value = value.Replace('\r', ' ').Replace('\n', ' ');
            return value.Length > MaxValueLength ? value[..MaxValueLength] + "..." : value;
        }
    }
}
