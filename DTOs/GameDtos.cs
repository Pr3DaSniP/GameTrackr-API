namespace GameTrackr.API.DTOs;

public record AddGameRequest(
    int IgdbId,
    string Title,
    string? CoverUrl,
    DateTime? ReleasedAt
);

public record UpdateGameRequest(
    string Title,
    string? CoverUrl,
    DateTime? ReleasedAt
);

public record GameDto(
    Guid Id,
    int IgdbId,
    string Title,
    string? CoverUrl,
    DateTime? ReleasedAt
);