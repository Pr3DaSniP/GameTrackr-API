using GameTrackr.API.Models;

namespace GameTrackr.API.DTOs;

public record AddUserGameRequest(
    int? IgdbId,
    int? SteamAppId,
    string Title,
    string? CoverUrl,
    DateTime? ReleasedAt,
    GameStatus Status,
    int? Rating,
    int PlaytimeMinutes,
    string? Notes,
    DateTime? StartedAt,
    DateTime? CompletedAt
);

public record UpdateUserGameRequest(
    GameStatus Status,
    int? Rating,
    int PlaytimeMinutes,
    string? Notes,
    DateTime? StartedAt,
    DateTime? CompletedAt
);

public record UserGameDto(
    Guid Id,
    Guid GameId,
    string Title,
    string? CoverUrl,
    GameStatus Status,
    int? Rating,
    int PlaytimeMinutes,
    string? Notes,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    DateTime UpdatedAt,
    int? SteamAppId,
    int? IgdbId
);