using System.Security.Claims;

namespace Gclopes.FinVault.DocumentIngestion.Models;

public static class CurrentUserClaims
{
    public static string GetRequiredOwnerId(this ClaimsPrincipal? principal)
    {
        var userId = principal?.FindFirstValue("finvault:user_id")
            ?? principal?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal?.FindFirstValue("sub");

        return !string.IsNullOrWhiteSpace(userId)
            ? userId
            : throw new UnauthorizedAccessException("The authenticated request has no user identifier.");
    }
}
