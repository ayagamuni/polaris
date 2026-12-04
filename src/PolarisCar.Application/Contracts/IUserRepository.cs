using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Contracts;

/// <summary>
/// Defines persistence operations for application users.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Gets a user by username or e-mail.
    /// </summary>
    /// <param name="identifier">The user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching user, or <c>null</c>.</returns>
    Task<AppUser?> GetByIdentifierAsync(string identifier, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a user by identifier.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching user, or <c>null</c>.</returns>
    Task<AppUser?> GetByIdAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the first available user for the requested role.
    /// </summary>
    /// <param name="role">The desired role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A matching user, or <c>null</c>.</returns>
    Task<AppUser?> GetFirstByRoleAsync(ApplicationRole role, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all users matching the provided identifiers.
    /// </summary>
    /// <param name="userIds">The user identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching users.</returns>
    Task<IReadOnlyCollection<AppUser>> GetByIdsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}
