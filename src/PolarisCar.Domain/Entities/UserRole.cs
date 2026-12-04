using PolarisCar.Domain.Enums;

namespace PolarisCar.Domain.Entities;

/// <summary>
/// Maps a user to an application role.
/// </summary>
public sealed class UserRole
{
    /// <summary>
    /// Gets or sets the user identifier.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the assigned role.
    /// </summary>
    public ApplicationRole Role { get; set; }

    /// <summary>
    /// Gets or sets the owning user.
    /// </summary>
    public AppUser? User { get; set; }
}
