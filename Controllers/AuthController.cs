using FluentValidation;
using GameTrackr.API.Data;
using GameTrackr.API.DTOs;
using GameTrackr.API.Models;
using GameTrackr.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameTrackr.API.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(
    AppDbContext db, 
    TokenService tokenService,
    IConfiguration _config,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator) : ControllerBase
{
    // POST /auth/register
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var validation = await registerValidator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var emailExists = await db.Users
            .AnyAsync(u => u.Email == request.Email.ToLower());

        if (emailExists)
            return Conflict("Email already in use.");

        var usernameExists = await db.Users
            .AnyAsync(u => u.Username == request.Username.ToLower());

        if (usernameExists)
            return Conflict("Username already taken.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email.ToLower(),
            Username = request.Username.ToLower(),
            DisplayUsername = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var token = tokenService.GenerateToken(user);

        Response.Cookies.Append("auth_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(
                double.Parse(_config["Jwt:ExpirationDays"]!))
        });

        return Ok(new { userId = user.Id, email = user.Email, username = user.DisplayUsername });
    }

    // POST /auth/login
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var validation = await loginValidator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var user = await db.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLower());

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized("Invalid email or password.");

        var token = tokenService.GenerateToken(user);

        Response.Cookies.Append("auth_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(
                double.Parse(_config["Jwt:ExpirationDays"]!))
        });

        return Ok(new { userId = user.Id, email = user.Email, username = user.DisplayUsername });
    }

    // POST /auth/logout
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("auth_token");
        return NoContent();
    }
}