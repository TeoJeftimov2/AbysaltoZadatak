using AbySalto.Mid.Domain.Entities;

namespace AbySalto.Mid.Application.Abstractions.Security;

public interface IPasswordHasher
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}
