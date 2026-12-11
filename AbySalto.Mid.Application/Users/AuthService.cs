using AbySalto.Mid.Application.Abstractions.Persistence;
using AbySalto.Mid.Application.Abstractions.Security;
using AbySalto.Mid.Application.Exceptions;
using AbySalto.Mid.Application.Users.Dtos;
using AbySalto.Mid.Domain.Entities;

namespace AbySalto.Mid.Application.Users;

public class AuthService(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    ICurrentUser currentUser) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await users.UsernameExistsAsync(username, cancellationToken))
            throw new ConflictException($"Username '{username}' is already taken.");
        if (await users.EmailExistsAsync(email, cancellationToken))
            throw new ConflictException($"Email '{email}' is already registered.");

        var user = new User(username, email, request.FirstName.Trim(), request.LastName.Trim());
        user.SetPasswordHash(passwordHasher.Hash(user, request.Password));

        users.Add(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await users.GetByUsernameOrEmailAsync(request.UsernameOrEmail.Trim(), cancellationToken);

        // Same message for unknown user and wrong password, so the endpoint can't be used to probe for accounts.
        if (user is null || !passwordHasher.Verify(user, request.Password))
            throw new UnauthorizedException("Invalid username/email or password.");

        return CreateAuthResponse(user);
    }

    public async Task<UserDto> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var user = await users.GetByIdAsync(currentUser.UserId, cancellationToken)
            ?? throw new UnauthorizedException("The user for this token no longer exists.");

        return UserDto.FromEntity(user);
    }

    private AuthResponse CreateAuthResponse(User user)
    {
        var token = tokenService.CreateToken(user);
        return new AuthResponse(token.Token, token.ExpiresAt, UserDto.FromEntity(user));
    }
}
