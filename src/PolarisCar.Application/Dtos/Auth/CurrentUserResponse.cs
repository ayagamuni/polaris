using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.Auth;

/// <summary>
/// Represents the authenticated user profile.
/// </summary>
public sealed class CurrentUserResponse
{
    /// <summary>
    /// Gets or sets the user identifier.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the username.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the e-mail address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the active role context.
    /// </summary>
    public ApplicationRole ActiveRole { get; set; }

    /// <summary>
    /// Gets or sets the assigned roles.
    /// </summary>
    public IReadOnlyCollection<ApplicationRole> AssignedRoles { get; set; } = Array.Empty<ApplicationRole>();

    /// <summary>
    /// Gets or sets the available dashboard contexts.
    /// </summary>
    public IReadOnlyCollection<ApplicationRole> AvailableContexts { get; set; } = Array.Empty<ApplicationRole>();
}