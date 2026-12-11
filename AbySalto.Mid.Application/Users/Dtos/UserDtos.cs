using System.ComponentModel.DataAnnotations;
using AbySalto.Mid.Domain.Entities;

namespace AbySalto.Mid.Application.Users.Dtos;

public record RegisterRequest(
    [Required, StringLength(50, MinimumLength = 3), RegularExpression("^[a-zA-Z0-9_.-]+$",
        ErrorMessage = "Username may contain only letters, digits, '_', '.' and '-'.")]
    string Username,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password,
    [Required, StringLength(100)] string FirstName,
    [Required, StringLength(100)] string LastName);

public record LoginRequest(
    [Required] string UsernameOrEmail,
    [Required] string Password);

public record UserDto(int Id, string Username, string Email, string FirstName, string LastName, DateTime CreatedAt)
{
    public static UserDto FromEntity(User user) =>
        new(user.Id, user.Username, user.Email, user.FirstName, user.LastName, user.CreatedAt);
}

public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserDto User);
