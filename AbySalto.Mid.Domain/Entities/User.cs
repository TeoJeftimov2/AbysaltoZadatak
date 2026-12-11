namespace AbySalto.Mid.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Username { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    public ICollection<FavoriteProduct> Favorites { get; private set; } = new List<FavoriteProduct>();
    public Basket? Basket { get; private set; }

    private User() { } // EF Core

    public User(string username, string email, string firstName, string lastName)
    {
        Username = username;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        CreatedAt = DateTime.UtcNow;
    }

    public void SetPasswordHash(string passwordHash) => PasswordHash = passwordHash;
}
