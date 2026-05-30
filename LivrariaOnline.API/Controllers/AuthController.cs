using LivrariaOnline.API.Extensions;
using LivrariaOnline.Application.DTOs.Auth;
using LivrariaOnline.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivrariaOnline.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register(
        [FromServices] IRegisterUser service,
        [FromBody] RegisterRequest request)
    {
        var response = await service.Execute(request);
        return CreatedAtAction(nameof(Me), response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login(
        [FromServices] ILoginUser service,
        [FromBody] LoginRequest request)
    {
        return Ok(await service.Execute(request));
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(MeResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me([FromServices] IGetCurrentUser service)
    {
        return Ok(await service.Execute(User.GetUserId()));
    }
}
