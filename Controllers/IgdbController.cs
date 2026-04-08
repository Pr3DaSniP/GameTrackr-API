using GameTrackr.API.DTOs;
using GameTrackr.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameTrackr.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class IgdbController(IgdbService igdbService) : ControllerBase
{
    // GET /igdb/search?query=
    [HttpGet("search")]
    public async Task<ActionResult<List<GameSearchResultDto>>> Search([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest("Query cannot be empty.");

        if (query.Length > 100)
            return BadRequest("Query must not exceed 100 characters.");

        var results = await igdbService.SearchGamesAsync(query);

        return Ok(results);
    }
}