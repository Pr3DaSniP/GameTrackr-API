using FluentValidation;
using GameTrackr.API.Data;
using GameTrackr.API.DTOs;
using GameTrackr.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameTrackr.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class ProfileController(
    AppDbContext db,
    CurrentUserService currentUser,
    IValidator<UpdateProfileRequest> profileValidator,
    IValidator<UpdatePasswordRequest> passwordValidator) : ControllerBase
{
    // GET /profile
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> GetProfile()
    {
        var userId = currentUser.GetRequiredUserId();

        var user = await db.Users
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null) return NotFound();

        var userGames = await db.UserGames
            .Where(ug => ug.UserId == userId)
            .ToListAsync();

        var stats = new ProfileStatsDto(
            TotalGames:    userGames.Count,
            Playing:       userGames.Count(g => g.Status == Models.GameStatus.Playing),
            Completed:     userGames.Count(g => g.Status == Models.GameStatus.Completed),
            OnHold:        userGames.Count(g => g.Status == Models.GameStatus.OnHold),
            Dropped:       userGames.Count(g => g.Status == Models.GameStatus.Dropped),
            PlanToPlay:    userGames.Count(g => g.Status == Models.GameStatus.PlanToPlay),
            TotalHours:    (int)Math.Round(userGames.Sum(g => g.PlaytimeMinutes) / 60.0),
            AverageRating: userGames.Where(g => g.Rating.HasValue).Any()
                ? Math.Round(userGames.Where(g => g.Rating.HasValue).Average(g => g.Rating!.Value), 1)
                : null
        );

        return Ok(new ProfileDto(
            user.Id,
            user.DisplayUsername,
            user.Email,
            user.AvatarUrl,
            user.SteamId,
            user.CreatedAt,
            stats
        ));
    }

    // PUT /profile
    [HttpPut]
    public async Task<ActionResult<ProfileDto>> UpdateProfile(UpdateProfileRequest request)
    {
        var validation = await profileValidator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var userId = currentUser.GetRequiredUserId();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return NotFound();

        // Check username uniqueness
        if (request.Username is not null && request.Username.ToLower() != user.Username)
        {
            var taken = await db.Users
                .AnyAsync(u => u.Username == request.Username.ToLower() && u.Id != userId);

            if (taken) return Conflict("Username already taken.");

            user.Username = request.Username.ToLower();
            user.DisplayUsername = request.Username;
        }

        if (request.AvatarUrl is not null)
            user.AvatarUrl = request.AvatarUrl;

        await db.SaveChangesAsync();

        return await GetProfile();
    }

    // PUT /profile/password
    [HttpPut("password")]
    public async Task<IActionResult> UpdatePassword(UpdatePasswordRequest request)
    {
        var validation = await passwordValidator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var userId = currentUser.GetRequiredUserId();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return NotFound();

        // Verify current password
        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            return BadRequest("Current password is incorrect.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await db.SaveChangesAsync();

        return NoContent();
    }

    // GET /profile/favorites
    [HttpGet("favorites")]
    public async Task<ActionResult<List<UserGameDto>>> GetFavorites()
    {
        var userId = currentUser.GetRequiredUserId();

        var favorites = await db.UserGames
            .Where(ug => ug.UserId == userId && ug.Rating.HasValue)
            .OrderByDescending(ug => ug.Rating)
            .Take(5)
            .Include(ug => ug.Game)
            .Select(ug => new UserGameDto(
                ug.Id, ug.GameId, ug.Game.Title, ug.Game.CoverUrl,
                ug.Status, ug.Rating, ug.PlaytimeMinutes,
                ug.Notes, ug.StartedAt, ug.CompletedAt, ug.UpdatedAt, ug.Game.SteamAppId, ug.Game.IgdbId))
            .ToListAsync();

        return Ok(favorites);
    }

    // GET /profile/recent
    [HttpGet("recent")]
    public async Task<ActionResult<List<UserGameDto>>> GetRecent()
    {
        var userId = currentUser.GetRequiredUserId();

        var recent = await db.UserGames
            .Where(ug => ug.UserId == userId)
            .OrderByDescending(ug => ug.UpdatedAt)
            .Take(5)
            .Include(ug => ug.Game)
            .Select(ug => new UserGameDto(
                ug.Id, ug.GameId, ug.Game.Title, ug.Game.CoverUrl,
                ug.Status, ug.Rating, ug.PlaytimeMinutes,
                ug.Notes, ug.StartedAt, ug.CompletedAt, ug.UpdatedAt, ug.Game.SteamAppId, ug.Game.IgdbId))
            .ToListAsync();

        return Ok(recent);
    }

    // DELETE /profile/me
    [HttpDelete("me")]
    public async Task<IActionResult> DeleteAccount()
    {
        var userId = currentUser.GetRequiredUserId();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return NotFound();

        db.Users.Remove(user);
        await db.SaveChangesAsync();

        // Clear the auth cookie
        Response.Cookies.Delete("auth_token");

        return NoContent();
    }
}