using Connect.API.Middleware;
using Connect.Application;
using Connect.Infrastructure;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using System.Globalization;

// Serilog Configuration
// Use UTC date for log filenames
var utcNow = DateTime.UtcNow;
var year = utcNow.ToString("yyyy", CultureInfo.InvariantCulture);
var month = utcNow.ToString("MM", CultureInfo.InvariantCulture);
var currentDate = utcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

// Logs/2026/10
var monthFolder = Path.Combine(AppContext.BaseDirectory, "Logs", year, month);

Directory.CreateDirectory(monthFolder);

// Logs/2026/10/Exceptions
var exceptionFolder = Path.Combine(monthFolder, "Exceptions");

Directory.CreateDirectory(exceptionFolder);

// Main application log file
var logFilePath = Path.Combine(monthFolder, $"{currentDate}_log.txt");

// Exception-only log file
var exceptionLogFilePath = Path.Combine(exceptionFolder, $"{currentDate}_exception_log.txt");

// Log output format
const string outputTemplate = "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] " + "[{SourceContext}] " + "{Message:lj}{NewLine}{Exception}";

// Configure Serilog
Log.Logger = new LoggerConfiguration().MinimumLevel.Information().MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning).Enrich.FromLogContext()

    // Console logging
    .WriteTo.Console(outputTemplate: outputTemplate)

    // General application logs
    .WriteTo.File(path: logFilePath, outputTemplate: outputTemplate,
        rollingInterval: RollingInterval.Infinite, shared: true)

    // Exception-only logs
    .WriteTo.Logger(exceptionLogger => exceptionLogger
        .Filter.ByIncludingOnly(
            logEvent => logEvent.Exception != null)
        .WriteTo.File(
            path: exceptionLogFilePath,
            outputTemplate: outputTemplate,
            rollingInterval: RollingInterval.Infinite,
            shared: true))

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

    // Build Application
    var app = builder.Build();

    // Serilog HTTP Request Logging
    app.UseSerilogRequestLogging();

    // Global Exception Handling Middleware
    app.UseExceptionHandler();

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
