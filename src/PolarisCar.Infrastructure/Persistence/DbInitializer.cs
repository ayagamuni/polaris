using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;
using PolarisCar.Infrastructure.Security;

namespace PolarisCar.Infrastructure.Persistence;

/// <summary>
/// Creates the database schema and seeds reference data.
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Ensures the database exists and starter users are available.
    /// </summary>
    /// <param name="serviceProvider">The root service provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public static async Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PolarisCarDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        bool usersExist;
        try
        {
            usersExist = await dbContext.Users.AnyAsync(cancellationToken);
        }
        catch (SqlException exception) when (
            exception.Number == 208 &&
            scope.ServiceProvider.GetRequiredService<IHostEnvironment>().IsDevelopment())
        {
            logger.LogWarning("The development database '{Database}' has no application schema; recreating it.",
                dbContext.Database.GetDbConnection().Database);

            await dbContext.Database.EnsureDeletedAsync(cancellationToken);
            await dbContext.Database.EnsureCreatedAsync(cancellationToken);
            usersExist = await dbContext.Users.AnyAsync(cancellationToken);
        }

        if (usersExist)
        {
            return;
        }

        var passwordHasher = new Pbkdf2PasswordHasher();
        var createdAt = DateTimeOffset.UtcNow;
        var users = CreateSeedUsers(passwordHasher, createdAt);
        await dbContext.Users.AddRangeAsync(users, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Seeded Polaris CAR sample users: initiator, owner, approver, owner.initiator, approver.lead. All default passwords are Password123! for local development only.");
    }

    private static IReadOnlyCollection<AppUser> CreateSeedUsers(Pbkdf2PasswordHasher passwordHasher, DateTimeOffset createdAtUtc)
    {
        return new[]
        {
            CreateUser(passwordHasher, createdAtUtc, "initiator", "Initiator User", "initiator@polaris.local", [ApplicationRole.Initiator]),
            CreateUser(passwordHasher, createdAtUtc, "owner", "Owner User", "owner@polaris.local", [ApplicationRole.Owner]),
            CreateUser(passwordHasher, createdAtUtc, "approver", "Approver User", "approver@polaris.local", [ApplicationRole.Approver]),
            CreateUser(passwordHasher, createdAtUtc, "owner.initiator", "Owner Initiator", "owner.initiator@polaris.local", [ApplicationRole.Initiator, ApplicationRole.Owner]),
            CreateUser(passwordHasher, createdAtUtc, "approver.lead", "Approver Lead", "approver.lead@polaris.local", [ApplicationRole.Initiator, ApplicationRole.Owner, ApplicationRole.Approver]),
        };
    }

    private static AppUser CreateUser(
        Pbkdf2PasswordHasher passwordHasher,
        DateTimeOffset createdAtUtc,
        string username,
        string displayName,
        string email,
        IReadOnlyCollection<ApplicationRole> roles)
    {
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Username = username,
            DisplayName = displayName,
            Email = email,
            PasswordHash = passwordHasher.Hash("Password123!"),
            IsActive = true,
            CreatedAtUtc = createdAtUtc,
        };

        foreach (var role in roles)
        {
            user.Roles.Add(new UserRole
            {
                UserId = user.Id,
                Role = role,
            });
        }

        return user;
    }
}