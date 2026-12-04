using PolarisCar.Domain.Enums;

namespace PolarisCar.Domain.Entities;

/// <summary>
/// Represents a JWT-backed sign-in session.
/// </summary>
public sealed class UserSession
{
    /// <summary>
    /// Gets or sets the unique token identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the signed-in user identifier.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the chosen role context for the session.
    /// </summary>
    public ApplicationRole Role { get; set; }

    /// <summary>
    /// Gets or sets the UTC creation timestamp.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the UTC expiry timestamp.
    /// </summary>
    public DateTimeOffset ExpiresAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the UTC revocation timestamp.
    /// </summary>
    public DateTimeOffset? RevokedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the signed-in user.
    /// </summary>
    public AppUser? User { get; set; }
}
