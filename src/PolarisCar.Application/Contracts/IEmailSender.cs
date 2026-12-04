using PolarisCar.Application.Models;

namespace PolarisCar.Application.Contracts;

/// <summary>
/// Sends notification e-mails.
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// Sends a rendered e-mail message.
    /// </summary>
    /// <param name="message">The message to send.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task SendAsync(NotificationMessage message, CancellationToken cancellationToken);
}
