namespace GameTrackr.API.Models;

public class UserOAuth
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Provider { get; set; } = null!;
    public string ProviderUserId { get; set; } = null!;

    // Navigation property — EF Core fait la jointure automatiquement
    public User User { get; set; } = null!;
}