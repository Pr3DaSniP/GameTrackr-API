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
public class SteamController(
    AppDbContext db,
    CurrentUserService currentUser,
    IgdbService igdbService,
    ILogger<SteamController> logger,
    SteamService steamService) : ControllerBase
{
    // POST /steam/connect
    // Links a Steam account to the current user
    [HttpPost("connect")]
    public async Task<IActionResult> Connect(ConnectSteamRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SteamId))
            return BadRequest("SteamId is required.");

        // Validate the SteamID exists
        var valid = await steamService.ValidateSteamIdAsync(request.SteamId);
        if (!valid)
            return BadRequest("Invalid or private Steam profile.");

        var userId = currentUser.GetRequiredUserId();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return NotFound();

        // Check if SteamID is already linked to another account
        var alreadyLinked = await db.Users
            .AnyAsync(u => u.SteamId == request.SteamId && u.Id != userId);
        if (alreadyLinked)
            return Conflict("This Steam account is already linked to another user.");

        user.SteamId = request.SteamId;
        await db.SaveChangesAsync();

        return Ok(new { steamId = request.SteamId });
    }

    // DELETE /steam/disconnect
    [HttpDelete("disconnect")]
    public async Task<IActionResult> Disconnect()
    {
        var userId = currentUser.GetRequiredUserId();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return NotFound();

        user.SteamId = null;
        await db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE /steam/achievements/{appId}/cache
    [HttpDelete("achievements/{appId}/cache")]
    public async Task<IActionResult> RefreshAchievements(int appId)
    {
        var userId = currentUser.GetRequiredUserId();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.SteamId is null)
            return BadRequest("No Steam account linked.");

        steamService.InvalidateAchievementsCache(user.SteamId, appId);
        return NoContent();
    }

    // GET /steam/games
    // Returns the user's Steam library
    [HttpGet("games")]
    public async Task<ActionResult<List<SteamGame>>> GetGames()
    {
        var userId = currentUser.GetRequiredUserId();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.SteamId is null)
            return BadRequest("No Steam account linked.");

        var games = await steamService.GetOwnedGamesAsync(user.SteamId);
        return Ok(games);
    }

    // POST /steam/import
    // Imports Steam games into the user's GameTrackr library
    [HttpPost("import")]
    public async Task<ActionResult<SteamImportResult>> ImportGames()
    {
        var userId = currentUser.GetRequiredUserId();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.SteamId is null)
            return BadRequest("No Steam account linked.");

        var steamGames = await steamService.GetOwnedGamesAsync(user.SteamId);

        // Get all games already in user's library
        var libraryGameIds = await db.UserGames
            .Where(ug => ug.UserId == userId)
            .Select(ug => ug.GameId)
            .ToListAsync();

        int imported = 0, skipped = 0, failed = 0;

        foreach (var steamGame in steamGames)
        {
            try
            {
                // 1. Check if game exists by SteamAppId
                var existingGame = await db.Games
                    .FirstOrDefaultAsync(g => g.SteamAppId == steamGame.AppId);

                // 2. If not found by SteamAppId, try to find via IGDB
                if (existingGame is null)
                {
                    var igdbGame = await igdbService.GetGameBySteamAppIdAsync(steamGame.AppId);

                    if (igdbGame is not null)
                    {
                        // Check if we already have this IGDB game
                        existingGame = await db.Games
                            .FirstOrDefaultAsync(g => g.IgdbId == igdbGame.Id);

                        if (existingGame is not null)
                        {
                            // Link SteamAppId to existing IGDB game
                            existingGame.SteamAppId = steamGame.AppId;
                        }
                        else
                        {
                            // Create game with both IgdbId and SteamAppId
                            existingGame = new Game
                            {
                                Id = Guid.NewGuid(),
                                IgdbId = igdbGame.Id,
                                SteamAppId = steamGame.AppId,
                                Title = igdbGame.Name,
                                CoverUrl = igdbGame.Cover is not null
                                    ? $"https://images.igdb.com/igdb/image/upload/t_cover_big/{igdbGame.Cover.ImageId}.jpg"
                                    : $"https://cdn.akamai.steamstatic.com/steam/apps/{steamGame.AppId}/library_600x900.jpg",
                                ReleasedAt = igdbGame.FirstReleaseDate is not null
                                    ? DateTimeOffset.FromUnixTimeSeconds(igdbGame.FirstReleaseDate.Value).UtcDateTime
                                    : null
                            };
                            db.Games.Add(existingGame);
                        }
                    }
                    else
                    {
                        // No IGDB match — create Steam-only game
                        existingGame = new Game
                        {
                            Id = Guid.NewGuid(),
                            IgdbId = null,
                            SteamAppId = steamGame.AppId,
                            Title = steamGame.Name,
                            CoverUrl = $"https://cdn.akamai.steamstatic.com/steam/apps/{steamGame.AppId}/library_600x900.jpg",
                            ReleasedAt = null
                        };
                        db.Games.Add(existingGame);
                    }

                    await db.SaveChangesAsync();
                }

                // 3. Check if already in user's library
                if (libraryGameIds.Contains(existingGame.Id))
                {
                    skipped++;
                    continue;
                }

                // 4. Add to library
                db.UserGames.Add(new UserGame
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    GameId = existingGame.Id,
                    Status = steamGame.PlaytimeForever > 0
                        ? GameStatus.Playing
                        : GameStatus.PlanToPlay,
                    PlaytimeMinutes = steamGame.PlaytimeForever,
                    UpdatedAt = DateTime.UtcNow
                });

                await db.SaveChangesAsync();
                imported++;
            }
            catch (Exception ex)
            {
                logger.LogError("Failed to import Steam game {Name}: {Error}", steamGame.Name, ex.Message);
                failed++;
            }
        }

        return Ok(new SteamImportResult(imported, skipped, failed));
    }

    // GET /steam/achievements/{appId}
    [HttpGet("achievements/{appId}")]
    public async Task<ActionResult<List<SteamAchievement>>> GetAchievements(int appId)
    {
        var userId = currentUser.GetRequiredUserId();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.SteamId is null)
            return BadRequest("No Steam account linked.");

        var achievements = await steamService.GetAchievementsAsync(user.SteamId, appId);
        return Ok(achievements);
    }
}