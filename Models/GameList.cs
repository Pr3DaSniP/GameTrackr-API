namespace GameTrackr.API.Models;

public class GameList
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    public string Name { get; set; } = null!;
    public bool IsPublic { get; set; }   

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<GameListEntry> Entries { get; set; } = [];
}