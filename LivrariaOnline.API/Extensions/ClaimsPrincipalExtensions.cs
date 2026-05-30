using System.Security.Claims;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(value, out var userId))
        {
            throw new UnauthorizedAppException("Token invalido ou usuario nao identificado.");
        }

        return userId;
    }
}
