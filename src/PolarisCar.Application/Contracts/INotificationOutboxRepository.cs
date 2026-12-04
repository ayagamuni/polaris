using PolarisCar.Domain.Entities;

namespace PolarisCar.Application.Contracts;

/// <summary>
/// Defines persistence operations for notification outbox messages.
/// </summary>
public interface INotificationOutboxRepository
{
    /// <summary>
    /// Adds a notification message to the outbox.
    /// </summary>
    /// <param name="message">The message to add.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task AddAsync(NotificationOutboxMessage message, CancellationToken cancellationToken);

    /// <summary>
    /// Gets due notification messages waiting to be sent.
    /// </summary>
    /// <param name="utcNow">The current UTC timestamp.</param>
    /// <param name="take">The maximum number of messages.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pending messages.</returns>
    Task<IReadOnlyCollection<NotificationOutboxMessage>> GetDueAsync(DateTimeOffset utcNow, int take, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending outbox changes.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
