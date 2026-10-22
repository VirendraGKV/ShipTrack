using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShipTrack.Application.Authentication;
using System.Security.Claims;

namespace ShipTrack.API.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]
    public sealed class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request,
            CancellationToken cancellationToken)
        {
            var response = await _authService.LoginAsync(
                request, cancellationToken);

            if (response is null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password, or account unavailable."
                });
            }

            return Ok(response);
        }


        [Authorize]
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            return Ok(new
            {
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                Email = User.FindFirstValue(ClaimTypes.Email),
                Roles = User.FindAll(ClaimTypes.Role)
                    .Select(claim => claim.Value)
                    .ToList()
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-check")]
        public IActionResult AdminCheck()
        {
            return Ok(new
            {
                message = "Admin authorization successful.",
                user = User.Identity?.Name,
                role = "Admin"
            });
        }

    }

}
