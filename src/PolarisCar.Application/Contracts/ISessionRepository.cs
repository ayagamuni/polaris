using PolarisCar.Domain.Entities;

namespace PolarisCar.Application.Contracts;

/// <summary>
/// Defines persistence operations for active JWT sessions.
/// </summary>
public interface ISessionRepository
{
    /// <summary>
    /// Adds a new user session.
    /// </summary>
    /// <param name="session">The session to add.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task AddAsync(UserSession session, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a session by identifier.
    /// </summary>
    /// <param name="sessionId">The session identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching session, or <c>null</c>.</returns>
    Task<UserSession?> GetAsync(Guid sessionId, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending session changes.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
