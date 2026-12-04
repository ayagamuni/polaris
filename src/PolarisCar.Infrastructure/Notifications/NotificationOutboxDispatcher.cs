using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PolarisCar.Application.Contracts;
using PolarisCar.Application.Models;

namespace PolarisCar.Infrastructure.Notifications;

/// <summary>
/// Background worker that drains queued notification messages.
/// </summary>
public sealed class NotificationOutboxDispatcher : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificationOutboxDispatcher> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="NotificationOutboxDispatcher"/> class.
    /// </summary>
    public NotificationOutboxDispatcher(IServiceProvider serviceProvider, ILogger<NotificationOutboxDispatcher> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Notification outbox processing failed.");
            }

            //await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

        }
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();
        var repository = scope.ServiceProvider.GetRequiredService<INotificationOutboxRepository>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        var dueMessages = await repository.GetDueAsync(clock.UtcNow(), 25, cancellationToken);

        foreach (var message in dueMessages)
        {
            try
            {
                var payload = JsonSerializer.Deserialize<NotificationOutboxPayload>(message.PayloadJson) ?? new NotificationOutboxPayload();
                await emailSender.SendAsync(new NotificationMessage(message.Recipient, payload.Subject, payload.HtmlBody, payload.Attachments), cancellationToken);
                message.SentAtUtc = clock.UtcNow();
                message.LastError = null;
            }
            catch (Exception exception)
            {
                message.Attempts++;
                message.LastError = exception.Message;
                message.NextAttemptAtUtc = clock.UtcNow().AddMinutes(Math.Min(30, message.Attempts * 2));
                _logger.LogError(exception, "Failed to send notification {MessageId}.", message.Id);
            }
        }

        if (dueMessages.Count > 0)
        {
            await repository.SaveChangesAsync(cancellationToken);
        }
    }
}
