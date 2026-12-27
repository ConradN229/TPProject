using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BE_DotNet8.DTOs.Auth;
using BE_DotNet8.Services.Interfaces;
using System.Security.Claims;

namespace BE_DotNet8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public sealed class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            var result = await _authService.LoginAsync(request, ct);

            if (result is null)
            {
                // mutual message for wrong password or email
                return Unauthorized(new
                {
                    message = "Email or password is wrong"
                });
            }

            return Ok(result);
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken ct)
        {
            var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue("sub");

            if (!int.TryParse(rawId, out var userId))
                return Unauthorized();

            var profile = await _authService.GetProfileAsync(userId, ct);

            if (profile is null)
                return Unauthorized();

            return Ok(profile);
        }
    }
}
