using Connect.API.Middleware;
using Connect.Application;
using Connect.Application.Common.Settings;
using Connect.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.Cookies;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;
using System.Globalization;
using System.Text;

// SERILOG CONFIGURATION

// Logs base directory
var logsPath = Path.Combine(AppContext.BaseDirectory, "Logs");

// Log format
const string compactTemplate =
    "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u3}] [{SourceContext}] " +
    "{Message:lj}{ExceptionSummary:l} | TraceId: {TraceId:l}{NewLine}";

// Detail: exception log only. Full exception + stack trace.
const string detailTemplate =
    "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u3}] [{SourceContext}] " +
    "{Message:lj} | TraceId: {TraceId:l}{NewLine}{Exception}";

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()

    // Reduce framework logging
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.With<TraceIdEnricher>()

    // =================================================
    // CONSOLE LOGGING
    // =================================================
    .WriteTo.Console(outputTemplate: compactTemplate)

    // =================================================
    // GENERAL LOGS
    // Logs/Oct2026/20261019_log.txt
    // =================================================
    .WriteTo.Map(logEvent => logEvent.Timestamp.ToString("MMMyyyy/yyyyMMdd", CultureInfo.InvariantCulture),
        (dateKey, writeTo) => writeTo.File(path: Path.Combine(logsPath, dateKey.Split('/')[0], $"{dateKey.Split('/')[1]}_log.txt"),
            outputTemplate: compactTemplate,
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
                outputTemplate: detailTemplate,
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


    //Jwt Authentication 
    builder.Services
    .AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .Validate(
        settings =>
            !string.IsNullOrWhiteSpace(settings.Issuer) &&
            !string.IsNullOrWhiteSpace(settings.Audience) &&
            !string.IsNullOrWhiteSpace(settings.SecretKey) &&
            Encoding.UTF8.GetByteCount(settings.SecretKey) >= 32 &&
            settings.AccessTokenExpirationMinutes is >= 1 and <= 60 &&
            settings.RefreshTokenExpirationDays is >= 1 and <= 90,
        "JWT configuration is invalid.")
    .ValidateOnStart();

    var jwtSettings = builder.Configuration
        .GetSection(JwtSettings.SectionName)
        .Get<JwtSettings>()
        ?? throw new InvalidOperationException(
            "JwtSettings configuration is missing.");

    var signingKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(jwtSettings.SecretKey));

    builder.Services
        .AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;

            options.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;

            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey,

                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,

                    ValidAlgorithms = new[]
                    {
                    SecurityAlgorithms.HmacSha256
                    },

                    ClockSkew = TimeSpan.FromSeconds(30),

                    NameClaimType = "unique_name",
                    RoleClaimType = "role"
                };
        });

    builder.Services.AddAuthorization(options =>
    {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
    });

    builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
    builder.Services.Configure<AwsSmsSettings>(builder.Configuration.GetSection(AwsSmsSettings.SectionName));
    
    builder.Services.Configure<MailSettings>(builder.Configuration.GetSection(MailSettings.SectionName));

    var connectSettings = builder.Configuration.GetSection(ConnectSettings.SectionName).Get<ConnectSettings>() ?? new ConnectSettings();

    // Normalize each entry: "https://connect.cognethro.com/" -> "https://connect.cognethro.com"
    var allowedOrigins = connectSettings.AllowedOrigins
        .Where(o => !string.IsNullOrWhiteSpace(o))
        .Select(o => new Uri(o.Trim()).GetLeftPart(UriPartial.Authority))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToArray();

    if (allowedOrigins.Length == 0)
        throw new InvalidOperationException("ConnectSettings:AllowedOrigins must contain at least one URL.");

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("ConnectCorsPolicy", policy =>
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // remove if you don't use cookies / credentials
        });
    });

    builder.Services.AddHttpContextAccessor();
    //End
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
        app.MapOpenApi().AllowAnonymous();
        app.MapScalarApiReference().AllowAnonymous();
    }

    // HTTP Request Pipeline
    app.UseHttpsRedirection();
    app.UseCors("ConnectCorsPolicy");
    app.UseAuthentication();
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
