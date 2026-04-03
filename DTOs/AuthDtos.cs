namespace GameTrackr.API.DTOs;

public record RegisterRequest(
    string Email,
    string Username,
    string Password
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    Guid UserId,
    string Username,
    string Email,
    string Token
);