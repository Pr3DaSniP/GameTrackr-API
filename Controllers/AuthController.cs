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
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var token = tokenService.GenerateToken(user);

        return Ok(new AuthResponse(user.Id, user.Username, user.Email, token));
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

        return Ok(new AuthResponse(user.Id, user.Username, user.Email, token));
    }
}