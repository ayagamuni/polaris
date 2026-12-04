using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Contracts;

/// <summary>
/// Creates JWT access tokens for authenticated users.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Creates a signed JWT for the specified user and role context.
    /// </summary>
    /// <param name="user">The authenticated user.</param>
    /// <param name="role">The chosen role context.</param>
    /// <param name="sessionId">The unique session identifier.</param>
    /// <param name="expiresAtUtc">The UTC expiry timestamp.</param>
    /// <returns>The signed token text.</returns>
    string CreateToken(AppUser user, ApplicationRole role, Guid sessionId, DateTimeOffset expiresAtUtc);
}
