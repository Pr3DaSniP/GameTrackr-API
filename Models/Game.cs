namespace GameTrackr.API.Models;

public class Game
{
    public Guid Id { get; set; }

    public int? IgdbId { get; set; } // public api igdb

    public int? SteamAppId { get; set; } // for linking to steam games

    public string Title { get; set; } = null!;
    public string? CoverUrl { get; set; } 
    public DateTime? ReleasedAt { get; set; } 

    // Navigation properties
    public ICollection<UserGame> UserGames { get; set; } = [];
}