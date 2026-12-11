using System.Security.Claims;
using AbySalto.Mid.Application.Abstractions.Security;
using AbySalto.Mid.Application.Exceptions;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AbySalto.Mid.Common;

/// <summary>
/// Reads the authenticated user from the JWT claims of the current HTTP request.
/// </summary>
public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int UserId
    {
        get
        {
            var sub = Principal?.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return IsAuthenticated && int.TryParse(sub, out var id)
                ? id
                : throw new UnauthorizedException("Authentication is required.");
        }
    }
}
