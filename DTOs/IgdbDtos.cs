using System.Text.Json.Serialization;

namespace GameTrackr.API.DTOs;

public record IgdbGameDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("cover")] IgdbCoverDto? Cover,
    [property: JsonPropertyName("rating")] double? Rating,
    [property: JsonPropertyName("first_release_date")] int? FirstReleaseDate,
    [property: JsonPropertyName("external_games")] List<IgdbExternalGame>? ExternalGames
);

public record IgdbExternalGame(
    [property: JsonPropertyName("uid")] string Uid,
    [property: JsonPropertyName("category")] int Category  // 1 = Steam
);

public record IgdbCoverDto(
    [property: JsonPropertyName("image_id")] string ImageId
);

public record GameSearchResultDto(
    int IgdbId,
    int? SteamAppId,
    string Title,
    string? CoverUrl,
    DateTime? ReleasedAt,
    double? Rating
);