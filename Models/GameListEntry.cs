namespace GameTrackr.API.Models;

public class GameListEntry
{
    public Guid Id { get; set; }
    public Guid GameListId { get; set; }
    public Guid GameId { get; set; }

    public int Position { get; set; }

    public GameList GameList { get; set; } = null!;
    public Game Game { get; set; } = null!;
}