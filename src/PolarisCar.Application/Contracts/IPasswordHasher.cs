namespace PolarisCar.Application.Contracts;

/// <summary>
/// Verifies local password hashes.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Hashes a plain-text password.
    /// </summary>
    /// <param name="password">The plain-text password.</param>
    /// <returns>The stored password hash.</returns>
    string Hash(string password);

    /// <summary>
    /// Verifies a plain-text password against the stored hash.
    /// </summary>
    /// <param name="password">The plain-text password.</param>
    /// <param name="hash">The stored password hash.</param>
    /// <returns><c>true</c> when the password matches; otherwise, <c>false</c>.</returns>
    bool Verify(string password, string hash);
}
