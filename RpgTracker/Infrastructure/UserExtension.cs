using System.Security.Claims;

namespace RpgTracker.Infrastructure
{
    public static class UserExtensions
    {
        public static Guid? GetUserId(this ClaimsPrincipal user)
        {
            var idValue =
                user.FindFirstValue(ClaimTypes.NameIdentifier) ??
                user.FindFirstValue("sub");

            if (idValue == null)
                return null;

            return Guid.TryParse(idValue, out var id) ? id : null;
        }
    }
}
