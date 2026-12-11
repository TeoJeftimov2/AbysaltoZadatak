namespace AbySalto.Mid.Application.Abstractions.Security;

/// <summary>
/// The user making the current request.
/// </summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    /// <summary>
    /// The id of the authenticated user. Throws <see cref="Exceptions.UnauthorizedException"/> if there is none.
    /// </summary>
    int UserId { get; }
}
