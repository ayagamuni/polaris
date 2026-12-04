using Microsoft.EntityFrameworkCore;
using PolarisCar.Application.Contracts;
using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;
using PolarisCar.Infrastructure.Persistence;

namespace PolarisCar.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IUserRepository"/>.
/// </summary>
public sealed class UserRepository : IUserRepository
{
    private readonly PolarisCarDbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRepository"/> class.
    /// </summary>
    public UserRepository(PolarisCarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public Task<AppUser?> GetByIdentifierAsync(string identifier, CancellationToken cancellationToken)
    {
        var normalized = identifier.Trim().ToUpperInvariant();
        return _dbContext.Users
            .Include(x => x.Roles)
            .SingleOrDefaultAsync(
                x => x.Username.ToUpper() == normalized || x.Email.ToUpper() == normalized,
                cancellationToken);
    }

    /// <inheritdoc />
    public Task<AppUser?> GetByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .Include(x => x.Roles)
            .SingleOrDefaultAsync(x => x.Id == userId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<AppUser?> GetFirstByRoleAsync(ApplicationRole role, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .Include(x => x.Roles)
            .Where(x => x.IsActive && x.Roles.Any(roleItem => roleItem.Role == role))
            .OrderBy(x => x.DisplayName)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<AppUser>> GetByIdsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
        {
            return Array.Empty<AppUser>();
        }

        return await _dbContext.Users
            .Include(x => x.Roles)
            .Where(x => userIds.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }
}
