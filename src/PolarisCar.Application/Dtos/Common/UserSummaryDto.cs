namespace PolarisCar.Application.Dtos.Common;

/// <summary>
/// Represents a lightweight user projection.
/// </summary>
public sealed class UserSummaryDto
{
    /// <summary>
    /// Gets or sets the user identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the e-mail address.
    /// </summary>
    public string Email { get; set; } = string.Empty;
}
