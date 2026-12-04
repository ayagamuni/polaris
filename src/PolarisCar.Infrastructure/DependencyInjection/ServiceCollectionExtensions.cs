using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PolarisCar.Application.Contracts;
using PolarisCar.Application.Options;
using PolarisCar.Application.Services;
using PolarisCar.Infrastructure.Email;
using PolarisCar.Infrastructure.Notifications;
using PolarisCar.Infrastructure.Persistence;
using PolarisCar.Infrastructure.Repositories;
using PolarisCar.Infrastructure.Security;
using PolarisCar.Infrastructure.Services;
using PolarisCar.Infrastructure.Storage;

namespace PolarisCar.Infrastructure.DependencyInjection;

/// <summary>
/// Registers infrastructure and application services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Polaris CAR application services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddPolarisCarInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.Configure<AttachmentOptions>(configuration.GetSection("Attachments"));
        services.Configure<NotificationOptions>(configuration.GetSection("Notifications"));

        services.AddSingleton(sp => sp.GetRequiredService<IOptions<JwtOptions>>().Value);
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<AttachmentOptions>>().Value);
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<NotificationOptions>>().Value);

        var connectionString = configuration.GetConnectionString("PolarisCar")
            ?? throw new InvalidOperationException("Connection string 'PolarisCar' is not configured.");

        services.AddDbContext<PolarisCarDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
            }));

        services.AddHttpContextAccessor();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
        services.AddScoped<INotificationOutboxRepository, NotificationOutboxRepository>();
        services.AddScoped<IAttachmentStore, FileSystemAttachmentStore>();
        services.AddScoped<ICurrentUserAccessor, HttpCurrentUserAccessor>();
        services.AddScoped<IClock, SystemClock>();
        services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IEmailSender, LoggingEmailSender>();
        services.AddScoped<IAuthService>(sp => new AuthService(
            sp.GetRequiredService<IUserRepository>(),
            sp.GetRequiredService<ISessionRepository>(),
            sp.GetRequiredService<IPasswordHasher>(),
            sp.GetRequiredService<ITokenService>(),
            sp.GetRequiredService<IClock>(),
            sp.GetRequiredService<JwtOptions>()));
        services.AddScoped<IWorkOrderService>(sp => new WorkOrderService(
            sp.GetRequiredService<IWorkOrderRepository>(),
            sp.GetRequiredService<IUserRepository>(),
            sp.GetRequiredService<IAttachmentStore>(),
            sp.GetRequiredService<INotificationOutboxRepository>(),
            sp.GetRequiredService<IClock>(),
            sp.GetRequiredService<AttachmentOptions>(),
            sp.GetRequiredService<NotificationOptions>()));

        services.AddHostedService<NotificationOutboxDispatcher>();
        return services;
    }
}