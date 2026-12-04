namespace PolarisCar.Application.Exceptions;

/// <summary>
/// Represents an authentication failure.
/// </summary>
public sealed class UnauthorizedException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthorizedException"/> class.
    /// </summary>
    /// <param name="message">The failure message.</param>
    public UnauthorizedException(string message)
        : base(message)
    {
    }
}