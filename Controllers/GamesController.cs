using FluentValidation;
using GameTrackr.API.Data;
using GameTrackr.API.Models;
using GameTrackr.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace GameTrackr.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class GamesController(
    AppDbContext db,
    IValidator<AddGameRequest> addValidator,
    IValidator<UpdateGameRequest> updateValidator) : ControllerBase
{
    // GET /games
    [HttpGet]
    public async Task<ActionResult<List<GameDto>>> GetAll()
    {
        var games = await db.Games
            .Select(g => new GameDto(
                g.Id,
                g.IgdbId,
                g.Title,
                g.CoverUrl,
                g.ReleasedAt
            ))
            .ToListAsync();

        return Ok(games);
    }

    // GET /games/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<GameDto>> GetById(Guid id)
    {
        var game = await db.Games
            .Where(g => g.Id == id)
            .Select(g => new GameDto(
                g.Id, 
                g.IgdbId, 
                g.Title, 
                g.CoverUrl, 
                g.ReleasedAt
            ))
            .FirstOrDefaultAsync();

        if (game is null)
            return NotFound();

        return Ok(game);
    }

    // POST /games
    [HttpPost]
    public async Task<ActionResult<GameDto>> Create(AddGameRequest request)
    {
        var validation = await addValidator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var existing = await db.Games
            .FirstOrDefaultAsync(g => g.IgdbId == request.IgdbId);

        if (existing is not null)
            return Conflict("A game with the same IGDB ID already exists.");

        var game = new Game
        {
            Id = Guid.NewGuid(),
            IgdbId = request.IgdbId,
            Title = request.Title,
            CoverUrl = request.CoverUrl,
            ReleasedAt = request.ReleasedAt
        };

        db.Games.Add(game);
        await db.SaveChangesAsync();

        var dto = new GameDto(
            game.Id, 
            game.IgdbId, 
            game.Title, 
            game.CoverUrl, 
            game.ReleasedAt
        );

        return CreatedAtAction(nameof(GetById), new { id = game.Id }, dto);
    }

    // PUT /games/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult<GameDto>> Update(Guid id, UpdateGameRequest request)
    {
        var validation = await updateValidator.ValidateAsync(request);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var game = await db.Games.FindAsync(id);
        if (game is null)
            return NotFound();

        game.Title = request.Title;
        game.CoverUrl = request.CoverUrl;
        game.ReleasedAt = request.ReleasedAt;

        await db.SaveChangesAsync();

        var dto = new GameDto(
            game.Id, 
            game.IgdbId, 
            game.Title, 
            game.CoverUrl, 
            game.ReleasedAt
        );

        return Ok(dto);
    }

    // DELETE /games/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var game = await db.Games.FindAsync(id);
        if (game is null)
            return NotFound();

        db.Games.Remove(game);
        await db.SaveChangesAsync();

        return NoContent();
    }
}