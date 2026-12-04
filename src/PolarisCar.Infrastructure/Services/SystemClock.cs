using PolarisCar.Application.Contracts;

namespace PolarisCar.Infrastructure.Services;

/// <summary>
/// Default system clock implementation.
/// </summary>
public sealed class SystemClock : IClock
{
    /// <inheritdoc />
    public DateTimeOffset UtcNow()
    {
        return DateTimeOffset.UtcNow;
    }

    /// <inheritdoc />
    public DateOnly Today()
    {
        return DateOnly.FromDateTime(DateTime.UtcNow.Date);
    }
}
