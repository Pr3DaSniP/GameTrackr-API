using GameTrackr.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameTrackr.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<UserOAuth> UserOAuths => Set<UserOAuth>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<UserGame> UserGames => Set<UserGame>();
    public DbSet<GameList> GameLists => Set<GameList>();
    public DbSet<GameListEntry> GameListEntries => Set<GameListEntry>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // User can have only one entry per game
        b.Entity<UserGame>()
            .HasIndex(x => new { x.UserId, x.GameId })
            .IsUnique();

        // Rapid lookup by IgdbId
        b.Entity<Game>()
            .HasIndex(x => x.IgdbId)
            .IsUnique()
            .HasFilter("[IgdbId] IS NOT NULL");

        // Save the status as text ("Playing") instead of number (1)
        b.Entity<UserGame>()
            .Property(x => x.Status)
            .HasConversion<string>();

        // Update timestamp automatically before each save
        b.Entity<UserGame>()
            .Property(x => x.UpdatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        b.Entity<User>()
            .HasMany(u => u.Library)
            .WithOne(ug => ug.User)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<User>()
            .HasMany(u => u.OAuthProviders)
            .WithOne(o => o.User)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<User>()
            .HasMany(u => u.Lists)
            .WithOne(l => l.User)
            .OnDelete(DeleteBehavior.Cascade);
    }
}