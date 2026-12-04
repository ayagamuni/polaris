using PolarisCar.Application.Dtos.Auth;
using PolarisCar.Application.Models;

namespace PolarisCar.Application.Contracts;

/// <summary>
/// Orchestrates authentication and role-context operations.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Authenticates a user and returns a bearer token.
    /// </summary>
    /// <param name="request">The login request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The authenticated login response.</returns>
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the current authenticated user profile.
    /// </summary>
    /// <param name="actor">The current actor.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The authenticated user profile.</returns>
    Task<CurrentUserResponse> GetCurrentAsync(ActorContext actor, CancellationToken cancellationToken);

    /// <summary>
    /// Switches the active role context for the signed-in user.
    /// </summary>
    /// <param name="actor">The current actor.</param>
    /// <param name="request">The switch-role request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A fresh bearer token for the requested role context.</returns>
    Task<LoginResponse> SwitchRoleAsync(ActorContext actor, SwitchRoleRequest request, CancellationToken cancellationToken);
}