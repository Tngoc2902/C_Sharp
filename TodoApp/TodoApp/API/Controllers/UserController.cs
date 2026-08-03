using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Interfaces;
using TodoApp.Infrastructure.Auth;


namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserRepository repo, IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (await repo.GetByEmailAsync(req.Email) is not null)
            return BadRequest("Email already exists.");

        var hash = auth.HashPassword(req.Password);
        var user = new User(req.Email, hash);
        await repo.AddAsync(user);

        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await repo.GetByEmailAsync(req.Email);
        if (user == null || !auth.VerifyPassword(req.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials");

        var token = auth.GenerateJwtToken(user);
        return Ok(new { token, userId = user.Id });
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetByEmailProfile(GetProfileRequest request)
    {
        var user = await repo.GetByEmailAsync(request.Email);
        if (user == null)
            return NotFound("User not found");
        return Ok(new { user.Email, user.Id ,user.PasswordHash});
    }

    [HttpGet]
    public async Task<ActionResult<List<User>>> GetProfile()
    {
        var user = await repo.GetByAsync();
        return Ok(user);
    }
}

public class RegisterRequest { public string Email { get; set; } = ""; public string Password { get; set; } = ""; }
public class LoginRequest { public string Email { get; set; } = ""; public string Password { get; set; } = ""; }

public class GetProfileRequest
{
    public Guid UserId { get; set; } = Guid.Empty;
    public string Email { get; set; } = ""; 
    public string Password { get; set; } = "";
    
}