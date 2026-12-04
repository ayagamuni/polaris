using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PolarisCar.Application.Contracts;
using PolarisCar.Application.Exceptions;
using PolarisCar.Application.Options;
using PolarisCar.Infrastructure.DependencyInjection;
using PolarisCar.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey))
{
    throw new InvalidOperationException("JWT signing key is not configured.");
}

builder.Services.AddProblemDetails();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Polaris CAR API",
        Version = "v1",
        Description = "Corrective action request workflow API with JWT bearer authentication.",
    });

    var bearerScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter a bearer token in the format: Bearer {token}",
    };

    options.AddSecurityDefinition("Bearer", bearerScheme);
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", document, null),
            new List<string>()
        },
    });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendDev", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200", "https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddPolarisCarInfrastructure(builder.Configuration);

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = true;
        options.SaveToken = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var sessionClaim = context.Principal?.FindFirstValue("session_id");
                if (!Guid.TryParse(sessionClaim, out var sessionId))
                {
                    context.Fail("The token session is invalid.");
                    return;
                }

                var sessionRepository = context.HttpContext.RequestServices.GetRequiredService<ISessionRepository>();
                var session = await sessionRepository.GetAsync(sessionId, context.HttpContext.RequestAborted);
                if (session is null)
                {
                    context.Fail("The token session no longer exists.");
                    return;
                }

                if (session.RevokedAtUtc.HasValue)
                {
                    context.Fail("The token session has been revoked.");
                    return;
                }

                if (session.ExpiresAtUtc <= DateTimeOffset.UtcNow)
                {
                    context.Fail("The token session has expired.");
                    return;
                }

                if (session.User is null || !session.User.IsActive)
                {
                    context.Fail("The user account is inactive.");
                    return;
                }

                var subject = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var role = context.Principal?.FindFirstValue(ClaimTypes.Role);
                if (!Guid.TryParse(subject, out var subjectUserId)
                    || subjectUserId != session.UserId
                    || !string.Equals(role, session.Role.ToString(), StringComparison.Ordinal))
                {
                    context.Fail("The token claims do not match the active session.");
                }
            },
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        var exception = feature?.Error;
        var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("GlobalExceptionHandler");
        if (exception is not null)
        {
            logger.LogError(exception, "Unhandled request failure for {Method} {Path}", context.Request.Method, context.Request.Path);
        }

        var statusCode = exception switch
        {
            ValidationException => StatusCodes.Status400BadRequest,
            UnauthorizedException => StatusCodes.Status401Unauthorized,
            ForbiddenException => StatusCodes.Status403Forbidden,
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        var title = exception switch
        {
            ValidationException => "Validation failed",
            UnauthorizedException => "Authentication failed",
            ForbiddenException => "Access denied",
            NotFoundException => "Resource not found",
            ConflictException => "Request conflict",
            _ => "Unexpected server error",
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception is null
                ? "An unexpected server error occurred."
                : statusCode == StatusCodes.Status500InternalServerError && !app.Environment.IsDevelopment()
                    ? "An unexpected server error occurred."
                    : exception.Message,
            Instance = context.Request.Path,
        };
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        await context.Response.WriteAsJsonAsync(problemDetails, cancellationToken: context.RequestAborted);
    });
});

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Polaris CAR API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "Polaris CAR API";
});

app.UseHttpsRedirection();
app.UseCors("FrontendDev");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health", new HealthCheckOptions
{
    AllowCachingResponses = false,
    Predicate = _ => true,
    ResponseWriter = WriteHealthResponseAsync,
});
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    AllowCachingResponses = false,
    Predicate = _ => false,
    ResponseWriter = WriteHealthResponseAsync,
});

using (var scope = app.Services.CreateScope())
{
    await DbInitializer.InitializeAsync(scope.ServiceProvider, app.Lifetime.ApplicationStopping);
}

app.Run();

return;

static Task WriteHealthResponseAsync(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";

    var payload = new
    {
        status = report.Status.ToString(),
        totalDuration = report.TotalDuration.TotalMilliseconds,
        entries = report.Entries.Select(entry => new
        {
            name = entry.Key,
            status = entry.Value.Status.ToString(),
            description = entry.Value.Description,
            duration = entry.Value.Duration.TotalMilliseconds,
            tags = entry.Value.Tags,
            exception = entry.Value.Exception?.Message,
        })
    };

    return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
}