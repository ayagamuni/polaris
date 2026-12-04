using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.Auth;

/// <summary>
/// Represents the response returned after a successful login.
/// </summary>
public sealed class LoginResponse
{
    /// <summary>
    /// Gets or sets the bearer access token.
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC access token expiry timestamp.
    /// </summary>
    public DateTimeOffset ExpiresAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the authenticated user identifier.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the authenticated display name.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the active role context.
    /// </summary>
    public ApplicationRole ActiveRole { get; set; }

    /// <summary>
    /// Gets or sets the role contexts available for dashboard switching.
    /// </summary>
    public IReadOnlyCollection<ApplicationRole> AvailableContexts { get; set; } = Array.Empty<ApplicationRole>();
}
