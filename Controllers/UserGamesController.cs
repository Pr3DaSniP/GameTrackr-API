using FluentValidation;
using GameTrackr.API.Data;
using GameTrackr.API.DTOs;
using GameTrackr.API.Models;
using GameTrackr.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameTrackr.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class UserGamesController(
    AppDbContext db,
    CurrentUserService currentUser,
    IValidator<AddUserGameRequest> addValidator,
    IValidator<UpdateUserGameRequest> updateValidator) : ControllerBase
{
    // GET /usergames
    [HttpGet]
    public async Task<ActionResult<List<UserGameDto>>> GetLibrary()
    {
        var userId = currentUser.GetRequiredUserId();

        var library = await db.UserGames
            .Where(ug => ug.UserId == userId)
            .Include(ug => ug.Game)
            .OrderByDescending(ug => ug.UpdatedAt)
            .Select(ug => new UserGameDto(
                ug.Id,
                ug.GameId,
                ug.Game.Title,
                ug.Game.CoverUrl,
                ug.Status,
                ug.Rating,
                ug.PlaytimeMinutes,
                ug.Notes,
                ug.StartedAt,
                ug.CompletedAt,
                ug.UpdatedAt,
                ug.Game.SteamAppId,
                ug.Game.IgdbId
            ))
            .ToListAsync();

        return Ok(library);
    }

    // POST /usergames
    [HttpPost]
    public async Task<ActionResult<UserGameDto>> AddGame(AddUserGameRequest request)
    {
        var validation = await addValidator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var userId = currentUser.GetRequiredUserId();

        var game = await db.Games
            .FirstOrDefaultAsync(g => g.IgdbId == request.IgdbId);

        if (game is null)
        {
            // Check if a Steam version of this game already exists
            var steamAppId = request.SteamAppId;
            if (steamAppId.HasValue)
            {
                var steamGame = await db.Games
                    .FirstOrDefaultAsync(g => g.SteamAppId == steamAppId);

                if (steamGame is not null)
                {
                    // Link IgdbId to existing Steam game instead of creating a duplicate
                    steamGame.IgdbId = request.IgdbId;
                    game = steamGame;
                }
            }

            if (game is null)
            {
                game = new Game
                {
                    Id = Guid.NewGuid(),
                    IgdbId = request.IgdbId,
                    SteamAppId = request.SteamAppId,
                    Title = request.Title,
                    CoverUrl = request.CoverUrl,
                    ReleasedAt = request.ReleasedAt
                };
                db.Games.Add(game);
            }
        }

        var alreadyExists = await db.UserGames
            .AnyAsync(ug => ug.UserId == userId && ug.GameId == game.Id);

        if (alreadyExists)
            return Conflict("This game is already in your library.");

        var userGame = new UserGame
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            GameId = game.Id,
            Status = request.Status,
            Rating = request.Rating,
            PlaytimeMinutes = request.PlaytimeMinutes,
            Notes = request.Notes,
            StartedAt = request.StartedAt,
            CompletedAt = request.CompletedAt,
            UpdatedAt = DateTime.UtcNow
        };

        db.UserGames.Add(userGame);
        await db.SaveChangesAsync();

        var dto = new UserGameDto(
            userGame.Id,
            game.Id,
            game.Title,
            game.CoverUrl,
            userGame.Status,
            userGame.Rating,
            userGame.PlaytimeMinutes,
            userGame.Notes,
            userGame.StartedAt,
            userGame.CompletedAt,
            userGame.UpdatedAt,
            game.SteamAppId,
            game.IgdbId
        );

        return CreatedAtAction(nameof(GetLibrary), dto);
    }

    // PUT /usergames/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<UserGameDto>> UpdateGame(Guid id, UpdateUserGameRequest request)
    {
        var validation = await updateValidator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var userId = currentUser.GetRequiredUserId();

        var userGame = await db.UserGames
            .Include(ug => ug.Game)
            .FirstOrDefaultAsync(ug => ug.Id == id);

        if (userGame is null)
            return NotFound();

        // CRITICAL: verify the entry belongs to the authenticated user
        // Without this check, any authenticated user could edit anyone's library
        if (userGame.UserId != userId)
            return Forbid();

        userGame.Status = request.Status;
        userGame.Rating = request.Rating;
        userGame.PlaytimeMinutes = request.PlaytimeMinutes;
        userGame.Notes = request.Notes;
        userGame.StartedAt = request.StartedAt;
        userGame.CompletedAt = request.CompletedAt;
        userGame.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return Ok(new UserGameDto(
            userGame.Id,
            userGame.GameId,
            userGame.Game.Title,
            userGame.Game.CoverUrl,
            userGame.Status,
            userGame.Rating,
            userGame.PlaytimeMinutes,
            userGame.Notes,
            userGame.StartedAt,
            userGame.CompletedAt,
            userGame.UpdatedAt,
            userGame.Game.SteamAppId,
            userGame.Game.IgdbId
        ));
    }

    // DELETE /usergames/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveGame(Guid id)
    {
        var userId = currentUser.GetRequiredUserId();

        var userGame = await db.UserGames
            .FirstOrDefaultAsync(ug => ug.Id == id);

        if (userGame is null)
            return NotFound();

        // CRITICAL: same ownership check as PUT
        if (userGame.UserId != userId)
            return Forbid();

        db.UserGames.Remove(userGame);
        await db.SaveChangesAsync();

        return NoContent();
    }
}