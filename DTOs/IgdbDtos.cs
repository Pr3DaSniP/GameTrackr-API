using System.Text.Json.Serialization;

namespace GameTrackr.API.DTOs;

public record IgdbGameDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("cover")] IgdbCoverDto? Cover,
    [property: JsonPropertyName("rating")] double? Rating,
    [property: JsonPropertyName("first_release_date")] int? FirstReleaseDate
);

public record IgdbCoverDto(
    [property: JsonPropertyName("image_id")] string ImageId
);

public record GameSearchResultDto(
    int IgdbId,
    string Title,
    string? CoverUrl,
    DateTime? ReleasedAt,
    double? Rating
);