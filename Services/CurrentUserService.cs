using System.Security.Claims;

namespace GameTrackr.API.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor)
{
    // Extracts the user ID from the JWT claims
    // Returns null if not authenticated or claim is missing
    public Guid? GetUserId()
    {
        var sub = httpContextAccessor.HttpContext?
            .User
            .FindFirstValue(ClaimTypes.NameIdentifier)
            ?? httpContextAccessor.HttpContext?
            .User
            .FindFirstValue("sub");

        return Guid.TryParse(sub, out var id) ? id : null;
    }

    // Throws if the user is not authenticated — use in protected endpoints
    public Guid GetRequiredUserId()
    {
        return GetUserId()
            ?? throw new UnauthorizedAccessException("User is not authenticated.");
    }
}