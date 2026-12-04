namespace PolarisCar.Application.Options;

/// <summary>
/// Stores notification settings.
/// </summary>
public sealed class NotificationOptions
{
    /// <summary>
    /// Gets or sets the non-production e-mail redirect mailbox.
    /// </summary>
    public string RedirectToEmail { get; set; } = "test-mailbox@acme.test";

    /// <summary>
    /// Gets or sets the deep-link base URL.
    /// </summary>
    public string AppBaseUrl { get; set; } = "https://localhost:7183";
}
