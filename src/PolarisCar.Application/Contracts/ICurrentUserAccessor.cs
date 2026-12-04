using PolarisCar.Application.Models;

namespace PolarisCar.Application.Contracts;

/// <summary>
/// Provides access to the authenticated user context.
/// </summary>
public interface ICurrentUserAccessor
{
    /// <summary>
    /// Gets the current authenticated actor.
    /// </summary>
    /// <returns>The current actor context.</returns>
    ActorContext GetCurrent();
}
