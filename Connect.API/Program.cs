using Connect.API.Middleware;
using Connect.Application;
using Connect.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using System.Globalization;

// SERILOG CONFIGURATION

// Logs base directory
var logsPath = Path.Combine(AppContext.BaseDirectory, "Logs");

// Log format
const string outputTemplate = "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] " + "[{SourceContext}] " + "{Message:lj}{NewLine}{Exception}";

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()

    // Reduce framework logging
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .Enrich.FromLogContext()

    // =================================================
    // CONSOLE LOGGING
    // =================================================
    .WriteTo.Console(outputTemplate: outputTemplate)

    // =================================================
    // GENERAL LOGS
    // Logs/Oct2026/20261019_log.txt
    // =================================================
    .WriteTo.Map(logEvent => logEvent.Timestamp.ToString("MMMyyyy/yyyyMMdd", CultureInfo.InvariantCulture),
        (dateKey, writeTo) => writeTo.File(path: Path.Combine(logsPath, dateKey.Split('/')[0], $"{dateKey.Split('/')[1]}_log.txt"),
            outputTemplate: outputTemplate,
            // Date is already included in the filename
            rollingInterval: RollingInterval.Infinite,
            // Daily log retention is managed separately
            retainedFileCountLimit: null,
            // Max 10 MB per log file before size rolling
            fileSizeLimitBytes: 10 * 1024 * 1024,
            rollOnFileSizeLimit: true,
            shared: true),
        // Limit open daily log sinks
        sinkMapCountLimit: 2)

    // =================================================
    // EXCEPTION LOGS
    // Logs/Oct2026/Exception/20261019_exception_log.txt
    // =================================================
    .WriteTo.Logger(exceptionLogger => exceptionLogger
        // Only events containing an Exception object
        .Filter.ByIncludingOnly(
            logEvent => logEvent.Exception != null)
        .WriteTo.Map(
            logEvent => logEvent.Timestamp.ToString("MMMyyyy/yyyyMMdd", CultureInfo.InvariantCulture),
            (dateKey, writeTo) => writeTo.File(
                path: Path.Combine(logsPath, dateKey.Split('/')[0],
                    "Exception", $"{dateKey.Split('/')[1]}_exception_log.txt"),
                outputTemplate: outputTemplate,
                rollingInterval: RollingInterval.Infinite,
                retainedFileCountLimit: null,
                fileSizeLimitBytes: 10 * 1024 * 1024,
                rollOnFileSizeLimit: true,
                shared: true),
            sinkMapCountLimit: 2))
    .CreateLogger();

// Application Startup
try
{
    Log.Information("Starting Connect API");

    var builder = WebApplication.CreateBuilder(args);

    // Serilog Integration with ASP.NET Core ILogger<T>
    builder.Host.UseSerilog();

    // Controllers and OpenAPI
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    // Global Exception Handler
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    // Clean Architecture dependencies
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    //Configure Cookie Authentication start

    builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "Connect.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.Path = "/";

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

    builder.Services.AddAuthorization();

    builder.Services.AddAntiforgery(options =>
    {
        options.HeaderName = "X-XSRF-TOKEN";

        options.Cookie.Name = "Connect.Antiforgery";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });
    //Configure Cookie Authentication end

    // Build Application
    var app = builder.Build();

    // Register your custom middleware near the top of the pipeline
    app.UseMiddleware<RequestPerformanceMiddleware>();

    // Global exception handling
    app.UseExceptionHandler();

    // Serilog HTTP request logging
    app.UseSerilogRequestLogging();

    // OpenAPI / Scalar
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    // HTTP Request Pipeline
    app.UseHttpsRedirection();

    app.UseAuthorization();

    // Controller Endpoints
    app.MapControllers();

    Log.Information("Connect API started successfully");

    // Run Application
    app.Run();
}
catch (Exception ex)
{
    // Log fatal application startup/host failures
    Log.Fatal(ex, "Connect API terminated unexpectedly");
    throw;
}
finally
{
    // Flush and close Serilog sinks
    Log.CloseAndFlush();
}
