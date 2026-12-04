using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PolarisCar.Application.Contracts;
using PolarisCar.Application.Models;
using PolarisCar.Application.Options;

namespace PolarisCar.Infrastructure.Email;

/// <summary>
/// Logs outgoing e-mails for local and test environments.
/// </summary>
public sealed class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;
    private readonly NotificationOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="LoggingEmailSender"/> class.
    /// </summary>
    public LoggingEmailSender(ILogger<LoggingEmailSender> logger, IOptions<NotificationOptions> options)
    {
        _logger = logger;
        _options = options.Value;
    }

    /// <inheritdoc />
    public Task SendAsync(NotificationMessage message, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var target = string.IsNullOrWhiteSpace(_options.RedirectToEmail) ? message.To : _options.RedirectToEmail;
        _logger.LogInformation(
            "Sending notification e-mail to {Target}. Original recipient: {Recipient}. Subject: {Subject}. Attachments: {Attachments}.",
            target,
            message.To,
            message.Subject,
            string.Join(", ", message.Attachments.Select(x => x.FileName)));
        _logger.LogDebug("Notification e-mail body: {Body}", message.HtmlBody);
        return Task.CompletedTask;
    }
}
