using Microsoft.EntityFrameworkCore;
using PolarisCar.Application.Contracts;
using PolarisCar.Domain.Entities;
using PolarisCar.Infrastructure.Persistence;

namespace PolarisCar.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ISessionRepository"/>.
/// </summary>
public sealed class SessionRepository : ISessionRepository
{
    private readonly PolarisCarDbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="SessionRepository"/> class.
    /// </summary>
    public SessionRepository(PolarisCarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public Task AddAsync(UserSession session, CancellationToken cancellationToken)
    {
        return _dbContext.UserSessions.AddAsync(session, cancellationToken).AsTask();
    }

    /// <inheritdoc />
    public Task<UserSession?> GetAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        return _dbContext.UserSessions
            .Include(x => x.User)
            .ThenInclude(x => x!.Roles)
            .SingleOrDefaultAsync(x => x.Id == sessionId, cancellationToken);
    }

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
