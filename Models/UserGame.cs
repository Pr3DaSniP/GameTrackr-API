namespace GameTrackr.API.Models;

public class UserGame
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public Guid GameId { get; set; }

    public GameStatus Status { get; set; }

    public int? Rating { get; set; }          // 1 to 10

    public int PlaytimeMinutes { get; set; }  // default 0

    public string? Notes { get; set; }      

    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Game Game { get; set; } = null!;
}