using PolarisCar.Domain.Enums;

namespace PolarisCar.Domain.Entities;

/// <summary>
/// Represents an authenticated application user.
/// </summary>
public sealed class AppUser
{
    /// <summary>
    /// Gets or sets the unique identifier of the user.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the username used for sign-in.
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name shown in the UI.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the e-mail address of the user.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the password hash for local authentication.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the user is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets or sets the UTC creation timestamp.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the optional last login timestamp.
    /// </summary>
    public DateTimeOffset? LastLoginAtUtc { get; set; }

    /// <summary>
    /// Gets the assigned application roles.
    /// </summary>
    public ICollection<UserRole> Roles { get; } = new List<UserRole>();
}
