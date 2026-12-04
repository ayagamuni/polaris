namespace PolarisCar.Application.Contracts;

/// <summary>
/// Provides the current UTC time to application services.
/// </summary>
public interface IClock
{
    /// <summary>
    /// Gets the current UTC timestamp.
    /// </summary>
    /// <returns>The current UTC timestamp.</returns>
    DateTimeOffset UtcNow();

    /// <summary>
    /// Gets the current business date in the configured plant time zone.
    /// </summary>
    /// <returns>The current business date.</returns>
    DateOnly Today();
}
