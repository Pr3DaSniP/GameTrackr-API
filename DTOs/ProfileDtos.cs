namespace GameTrackr.API.DTOs;

public record ProfileDto(
    Guid UserId,
    string Username,
    string Email,
    string? AvatarUrl,
    string? SteamId,
    DateTime CreatedAt,
    ProfileStatsDto Stats
);

public record ProfileStatsDto(
    int TotalGames,
    int Playing,
    int Completed,
    int OnHold,
    int Dropped,
    int PlanToPlay,
    int TotalHours,
    double? AverageRating
);

public record UpdateProfileRequest(
    string? Username,
    string? AvatarUrl
);

public record UpdatePasswordRequest(
    string CurrentPassword,
    string NewPassword
);