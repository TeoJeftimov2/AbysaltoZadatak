using AbySalto.Mid.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using IAppPasswordHasher = AbySalto.Mid.Application.Abstractions.Security.IPasswordHasher;

namespace AbySalto.Mid.Infrastructure.Security;

/// <summary>
/// Uses ASP.NET Core Identity's hasher (PBKDF2 with a per-password salt) without the rest of Identity.
/// </summary>
public class PasswordHasher : IAppPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(User user, string password) => _hasher.HashPassword(user, password);

    public bool Verify(User user, string password) =>
        _hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}
