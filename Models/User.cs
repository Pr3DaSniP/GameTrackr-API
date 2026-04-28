namespace GameTrackr.API.Models;

public class User
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string DisplayUsername { get; set; } = null!;
    public string? PasswordHash { get; set; }
    public string? AvatarUrl { get; set; }
    public string? SteamId { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public ICollection<UserOAuth> OAuthProviders { get; set; } = [];
    public ICollection<UserGame> Library { get; set; } = [];
    public ICollection<GameList> Lists { get; set; } = [];
}