using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using GameTrackr.API.DTOs;
using Microsoft.Extensions.Caching.Memory;

namespace GameTrackr.API.Services;

public class IgdbService(
    IHttpClientFactory httpClientFactory,
    IConfiguration config,
    IMemoryCache cache,
    ILogger<IgdbService> logger)
{
    private const string TokenCacheKey = "igdb_access_token";
    private const string SearchCachePrefix = "igdb_search_";

    private async Task<string> GetAccessTokenAsync()
    {
        // Return cached token if still valid
        if (cache.TryGetValue(TokenCacheKey, out string? cachedToken) && cachedToken is not null)
            return cachedToken;

        var clientId = config["Igdb:ClientId"]!;
        var clientSecret = config["Igdb:ClientSecret"]!;

        var client = httpClientFactory.CreateClient();

        var response = await client.PostAsync(
            $"https://id.twitch.tv/oauth2/token" +
            $"?client_id={clientId}" +
            $"&client_secret={clientSecret}" +
            $"&grant_type=client_credentials",
            null);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var tokenResponse = JsonSerializer.Deserialize<TwitchTokenResponse>(json);

        if (tokenResponse is null)
            throw new Exception("Failed to deserialize Twitch token response.");

        var expiry = TimeSpan.FromSeconds(tokenResponse.ExpiresIn - 60);
        cache.Set(TokenCacheKey, tokenResponse.AccessToken, expiry);

        logger.LogInformation("IGDB access token refreshed, expires in {Expiry}", expiry);

        return tokenResponse.AccessToken;
    }

    public async Task<List<GameSearchResultDto>> SearchGamesAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        var cacheKey = $"{SearchCachePrefix}{query.ToLower().Trim()}";

        if (cache.TryGetValue(cacheKey, out List<GameSearchResultDto>? cached) && cached is not null)
        {
            logger.LogInformation("IGDB search cache hit for query: {Query}", query);
            return cached;
        }

        var token = await GetAccessTokenAsync();
        var clientId = config["Igdb:ClientId"]!;

        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("Client-ID", clientId);
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

        var body = $"""
            search "{query}";
            fields id, name, cover.image_id, rating, first_release_date, external_games.uid, external_games.category;
            where version_parent = null;
            limit 10;
            """;

        var response = await client.PostAsync(
            "https://api.igdb.com/v4/games",
            new StringContent(body, Encoding.UTF8, "text/plain"));

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        // Log json 
        logger.LogInformation("IGDB search response for query '{Query}': {Json}", query, json);

        var games = JsonSerializer.Deserialize<List<IgdbGameDto>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });


        if (games is null)
            return [];

        var results = games.Select(g => {
            var steamAppId = g.ExternalGames?
                .FirstOrDefault(e => e.Category == 1)?.Uid;

            return new GameSearchResultDto(
                IgdbId:    g.Id,
                Title:     g.Name,
                CoverUrl:  g.Cover is not null
                    ? $"https://images.igdb.com/igdb/image/upload/t_cover_big/{g.Cover.ImageId}.jpg"
                    : null,
                ReleasedAt: g.FirstReleaseDate is not null
                    ? DateTimeOffset.FromUnixTimeSeconds(g.FirstReleaseDate.Value).UtcDateTime
                    : null,
                Rating:    g.Rating,
                SteamAppId: steamAppId is not null ? int.Parse(steamAppId) : null
            );
        }).ToList();

        cache.Set(cacheKey, results, TimeSpan.FromMinutes(10));

        return results;
    }

    public async Task<IgdbGameDto?> GetGameBySteamAppIdAsync(int steamAppId)
    {
        var token = await GetAccessTokenAsync();
        var clientId = config["Igdb:ClientId"]!;

        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("Client-ID", clientId);
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

        var body = $"""
            fields id, name, cover.image_id, rating, first_release_date;
            where external_games.uid = "{steamAppId}" & external_games.category = 1;
            limit 1;
            """;

        var response = await client.PostAsync(
            "https://api.igdb.com/v4/games",
            new StringContent(body, Encoding.UTF8, "text/plain"));

        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        var games = JsonSerializer.Deserialize<List<IgdbGameDto>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return games?.FirstOrDefault();
    }

    // Internal record for Twitch token deserialization
    private record TwitchTokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn
    );
}