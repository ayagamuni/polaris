namespace PolarisCar.Application.Exceptions;

/// <summary>
/// Represents a conflicting update or business state.
/// </summary>
public sealed class ConflictException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class.
    /// </summary>
    /// <param name="message">The failure message.</param>
    public ConflictException(string message)
        : base(message)
    {
    }
}