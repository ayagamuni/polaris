using PolarisCar.Application.Contracts;
using PolarisCar.Application.Dtos.Auth;
using PolarisCar.Application.Exceptions;
using PolarisCar.Application.Models;
using PolarisCar.Application.Options;
using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;
using PolarisCar.Domain.Security;

namespace PolarisCar.Application.Services;

/// <summary>
/// Handles authentication and role-context switching.
/// </summary>
public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IClock _clock;
    private readonly JwtOptions _jwtOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthService"/> class.
    /// </summary>
    public AuthService(
        IUserRepository userRepository,
        ISessionRepository sessionRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IClock clock,
        JwtOptions jwtOptions)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _clock = clock;
        _jwtOptions = jwtOptions;
    }

    /// <inheritdoc />
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var user = await _userRepository.GetByIdentifierAsync(request.UserName, cancellationToken);
        if (user is null || !user.IsActive || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid username or password.");
        }

        var assignedRoles = GetAssignedRoles(user);
        if (assignedRoles.Count == 0)
        {
            throw new ForbiddenException("This account does not have any role assigned in the system.");
        }

        user.LastLoginAtUtc = _clock.UtcNow();
        return await CreateLoginResponseAsync(user, assignedRoles.MaxBy(role => (int)role), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<CurrentUserResponse> GetCurrentAsync(ActorContext actor, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(actor.UserId, cancellationToken)
            ?? throw new UnauthorizedException("The authenticated user account could not be found.");

        if (!user.IsActive)
        {
            throw new UnauthorizedException("The authenticated user account is inactive.");
        }

        var assignedRoles = GetAssignedRoles(user);
        return new CurrentUserResponse
        {
            UserId = user.Id,
            UserName = user.Username,
            DisplayName = user.DisplayName,
            Email = user.Email,
            ActiveRole = actor.ActiveRole,
            AssignedRoles = assignedRoles,
            AvailableContexts = RolePolicy.GetAvailableContexts(assignedRoles),
        };
    }

    /// <inheritdoc />
    public async Task<LoginResponse> SwitchRoleAsync(ActorContext actor, SwitchRoleRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!RolePolicy.CanOperateAs(actor.AssignedRoles, request.RequestedRole))
        {
            throw new ForbiddenException("You are not authorized to access the requested dashboard.");
        }

        var user = await _userRepository.GetByIdAsync(actor.UserId, cancellationToken)
            ?? throw new UnauthorizedException("The authenticated user account could not be found.");

        if (!user.IsActive)
        {
            throw new UnauthorizedException("The authenticated user account is inactive.");
        }

        return await CreateLoginResponseAsync(user, request.RequestedRole, cancellationToken);
    }

    private async Task<LoginResponse> CreateLoginResponseAsync(AppUser user, ApplicationRole role, CancellationToken cancellationToken)
    {
        var assignedRoles = GetAssignedRoles(user);
        var sessionId = Guid.NewGuid();
        var expiresAtUtc = _clock.UtcNow().AddMinutes(_jwtOptions.AccessTokenMinutes);
        var session = new UserSession
        {
            Id = sessionId,
            UserId = user.Id,
            Role = role,
            CreatedAtUtc = _clock.UtcNow(),
            ExpiresAtUtc = expiresAtUtc,
        };

        await _sessionRepository.AddAsync(session, cancellationToken);
        await _sessionRepository.SaveChangesAsync(cancellationToken);

        return new LoginResponse
        {
            AccessToken = _tokenService.CreateToken(user, role, sessionId, expiresAtUtc),
            ExpiresAtUtc = expiresAtUtc,
            UserId = user.Id,
            DisplayName = user.DisplayName,
            ActiveRole = role,
            AvailableContexts = RolePolicy.GetAvailableContexts(assignedRoles),
        };
    }

    private static IReadOnlyCollection<ApplicationRole> GetAssignedRoles(AppUser user)
    {
        return user.Roles
            .Select(role => role.Role)
            .Distinct()
            .OrderBy(role => (int)role)
            .ToArray();
    }
}
