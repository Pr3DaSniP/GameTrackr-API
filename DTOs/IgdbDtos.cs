namespace GameTrackr.API.DTOs;

public record IgdbGameDto(
    int Id,
    string Name,
    IgdbCoverDto? Cover,
    double? Rating,
    int? FirstReleaseDate  // Unix timestamp
);

public record IgdbCoverDto(
    string ImageId
);

public record GameSearchResultDto(
    int IgdbId,
    string Title,
    string? CoverUrl,
    DateTime? ReleasedAt,
    double? Rating
);