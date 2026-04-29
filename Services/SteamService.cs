using System.Text.Json;
using System.Text.Json.Serialization;
using GameTrackr.API.DTOs;
using Microsoft.Extensions.Caching.Memory;

namespace GameTrackr.API.Services;

public class SteamService(
    IHttpClientFactory httpClientFactory,
    IConfiguration config,
    IMemoryCache cache,
    ILogger<SteamService> logger)
{
    private readonly string _apiKey = config["Steam:ApiKey"]!;
    private const string BaseUrl = "https://api.steampowered.com";

    // Get owned games for a Steam user
    public async Task<List<SteamGame>> GetOwnedGamesAsync(string steamId)
    {
        var cacheKey = $"steam_games_{steamId}";
        if (cache.TryGetValue(cacheKey, out List<SteamGame>? cached) && cached is not null)
            return cached;

        var client = httpClientFactory.CreateClient();
        var url = $"{BaseUrl}/IPlayerService/GetOwnedGames/v1/" +
                  $"?key={_apiKey}&steamid={steamId}&include_appinfo=true&include_played_free_games=true";

        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<SteamOwnedGamesResponse>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var games = data?.Response?.Games ?? [];

        cache.Set(cacheKey, games, TimeSpan.FromMinutes(30));
        return games;
    }

    public void InvalidateAchievementsCache(string steamId, int appId)
    {
        var cacheKey = $"steam_achievements_{steamId}_{appId}";
        cache.Remove(cacheKey);
    }

    // Get achievements for a specific game
    public async Task<List<SteamAchievement>> GetAchievementsAsync(string steamId, int appId)
    {
        var cacheKey = $"steam_achievements_{steamId}_{appId}";
        if (cache.TryGetValue(cacheKey, out List<SteamAchievement>? cached) && cached is not null)
            return cached;

        var client = httpClientFactory.CreateClient();

        // Get achievement schema (names and descriptions)
        var schemaUrl = $"{BaseUrl}/ISteamUserStats/GetSchemaForGame/v2/" +
                        $"?key={_apiKey}&appid={appId}";

        // Get player achievements (which ones are unlocked)
        var playerUrl = $"{BaseUrl}/ISteamUserStats/GetPlayerAchievements/v1/" +
                        $"?key={_apiKey}&steamid={steamId}&appid={appId}";

        try
        {
            var schemaTask = client.GetStringAsync(schemaUrl);
            var playerTask = client.GetStringAsync(playerUrl);
            await Task.WhenAll(schemaTask, playerTask);

            var schemaData = JsonSerializer.Deserialize<SteamSchemaResponse>(
                await schemaTask, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var playerData = JsonSerializer.Deserialize<SteamPlayerAchievementsResponse>(
                await playerTask, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var schema = schemaData?.Game?.AvailableGameStats?.Achievements ?? [];
            var playerAchievements = playerData?.Playerstats?.Achievements ?? [];

            var achievements = playerAchievements.Select(pa =>
            {
                var info = schema.FirstOrDefault(s =>
                    string.Equals(s.Name, pa.ApiName, StringComparison.OrdinalIgnoreCase));

                return new SteamAchievement(
                    ApiName:     pa.ApiName,
                    Name:        info?.DisplayName ?? pa.ApiName,
                    Description: info?.Description ?? "",
                    Achieved:    pa.Achieved == 1,
                    UnlockTime:  pa.Achieved == 1 && pa.UnlockTime > 0
                        ? DateTimeOffset.FromUnixTimeSeconds(pa.UnlockTime).UtcDateTime
                        : null
                );
            }).ToList();

            cache.Set(cacheKey, achievements, TimeSpan.FromMinutes(15));
            return achievements;
        }
        catch (Exception ex)
        {
            logger.LogWarning("Failed to get achievements for appId {AppId}: {Error}", appId, ex.Message);
            return [];
        }
    }

    // Validate SteamID exists and profile is public
    public async Task<bool> ValidateSteamIdAsync(string steamId)
    {
        try
        {
            var client = httpClientFactory.CreateClient();
            var url = $"{BaseUrl}/ISteamUser/GetPlayerSummaries/v2/" +
                      $"?key={_apiKey}&steamids={steamId}";

            var response = await client.GetStringAsync(url);
            var data = JsonSerializer.Deserialize<SteamPlayerSummaryResponse>(response,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return data?.Response?.Players?.Any() == true;
        }
        catch
        {
            return false;
        }
    }

    // Internal deserialization records
    private record SteamOwnedGamesResponse(SteamOwnedGamesData? Response);
    private record SteamOwnedGamesData(List<SteamGame>? Games);

    private record SteamSchemaResponse(SteamGameSchema? Game);
    private record SteamGameSchema(SteamAvailableStats? AvailableGameStats);
    private record SteamAvailableStats(List<SteamAchievementSchema>? Achievements);
    private record SteamAchievementSchema(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("displayName")] string DisplayName,
        [property: JsonPropertyName("description")] string? Description
    );

    private record SteamPlayerAchievementsResponse(SteamPlayerStats? Playerstats);
    private record SteamPlayerStats(List<SteamPlayerAchievement>? Achievements);
    private record SteamPlayerAchievement(
        [property: JsonPropertyName("apiname")] string ApiName,
        [property: JsonPropertyName("achieved")] int Achieved,
        [property: JsonPropertyName("unlocktime")] long UnlockTime
    );

    private record SteamPlayerSummaryResponse(SteamPlayerSummaryData? Response);
    private record SteamPlayerSummaryData(List<object>? Players);
}