namespace PolarisCar.Domain.Exceptions;

/// <summary>
/// Represents a business rule violation raised by the domain.
/// </summary>
public sealed class DomainException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class.
    /// </summary>
    /// <param name="message">The end-user safe error message.</param>
    public DomainException(string message)
        : base(message)
    {
    }
}
