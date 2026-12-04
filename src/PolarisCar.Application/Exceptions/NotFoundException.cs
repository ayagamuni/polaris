namespace PolarisCar.Application.Exceptions;

/// <summary>
/// Represents a missing resource error.
/// </summary>
public sealed class NotFoundException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotFoundException"/> class.
    /// </summary>
    /// <param name="message">The failure message.</param>
    public NotFoundException(string message)
        : base(message)
    {
    }
}