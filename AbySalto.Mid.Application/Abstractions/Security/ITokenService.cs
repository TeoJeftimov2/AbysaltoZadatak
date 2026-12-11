using AbySalto.Mid.Domain.Entities;

namespace AbySalto.Mid.Application.Abstractions.Security;

public record AccessToken(string Token, DateTime ExpiresAt);

public interface ITokenService
{
    AccessToken CreateToken(User user);
}
