namespace GameTrackr.API.DTOs;

public record SteamGame(
    int AppId,
    string Name,
    int PlaytimeForever  // minutes
);

public record SteamAchievement(
    string ApiName,
    string Name,
    string Description,
    bool Achieved,
    DateTime? UnlockTime
);

public record SteamGameWithAchievements(
    int AppId,
    string Name,
    string? CoverUrl,
    int PlaytimeForever,
    List<SteamAchievement> Achievements
);

public record ConnectSteamRequest(
    string SteamId
);

public record SteamImportResult(
    int Imported,
    int Skipped,
    int Failed
);