using System.Security.Claims;

namespace DealerStockApi.Security;

public static class ClaimsPrincipalExtensions
{
    public static int GetDealerId(this ClaimsPrincipal user)
    {
        var claimValue = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Dealer identity claim is missing.");

        if (!int.TryParse(claimValue, out var dealerId))
        {
            throw new UnauthorizedAccessException("Dealer identity claim is invalid.");
        }

        return dealerId;
    }
}
