namespace PolarisCar.Application.Exceptions;

/// <summary>
/// Represents a forbidden application operation.
/// </summary>
public sealed class ForbiddenException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ForbiddenException"/> class.
    /// </summary>
    /// <param name="message">The failure message.</param>
    public ForbiddenException(string message)
        : base(message)
    {
    }
}