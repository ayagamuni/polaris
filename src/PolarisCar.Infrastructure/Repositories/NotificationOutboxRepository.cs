using Microsoft.EntityFrameworkCore;
using PolarisCar.Application.Contracts;
using PolarisCar.Domain.Entities;
using PolarisCar.Infrastructure.Persistence;

namespace PolarisCar.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="INotificationOutboxRepository"/>.
/// </summary>
public sealed class NotificationOutboxRepository : INotificationOutboxRepository
{
    private readonly PolarisCarDbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="NotificationOutboxRepository"/> class.
    /// </summary>
    public NotificationOutboxRepository(PolarisCarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public Task AddAsync(NotificationOutboxMessage message, CancellationToken cancellationToken)
    {
        return _dbContext.NotificationOutboxMessages.AddAsync(message, cancellationToken).AsTask();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<NotificationOutboxMessage>> GetDueAsync(DateTimeOffset utcNow, int take, CancellationToken cancellationToken)
    {
        return await _dbContext.NotificationOutboxMessages
            .Where(x => x.SentAtUtc == null && x.NextAttemptAtUtc <= utcNow)
            .OrderBy(x => x.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
