using AbySalto.Mid.Application.Users;
using AbySalto.Mid.Application.Users.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AbySalto.Mid.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    [Produces("application/json")]
    public class UsersController(IAuthService authService) : ControllerBase
    {
        /// <summary>Returns the currently logged-in user.</summary>
        [HttpGet("me")]
        [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken cancellationToken)
        {
            return Ok(await authService.GetCurrentUserAsync(cancellationToken));
        }
    }
}
