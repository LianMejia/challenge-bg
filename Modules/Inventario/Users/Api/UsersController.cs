// Modules/Seguridad/Users/Api/UsersController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ChallengeBG.Modules.Users.Services;
using ChallengeBG.Modules.Users.Api;

namespace ChallengeBG.Modules.Users.Api;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await _userService.Authenticate(request);
        
        if (result == null)
            return Unauthorized(new { message = "Usuario o contraseña incorrectos" });

        return Ok(result);
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] CreateUserDto dto)
    {
        var user = await _userService.Create(dto);
        return CreatedAtAction(nameof(GetByUsername), new { username = user.Username }, user);
    }

    [HttpGet("{username}")]
    [Authorize]
    public async Task<IActionResult> GetByUsername(string username)
    {
        var user = await _userService.GetByUsername(username);
        if (user == null)
            return NotFound();
            
        return Ok(user);
    }
}