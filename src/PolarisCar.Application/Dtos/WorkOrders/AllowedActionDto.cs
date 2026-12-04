namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents a UI action allowed for the current user.
/// </summary>
public sealed class AllowedActionDto
{
    /// <summary>
    /// Gets or sets the action key.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the action label.
    /// </summary>
    public string Label { get; set; } = string.Empty;
}
