using Bistro.Web.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace Bistro.Web.Services;
public class BistroCookieEvents(BistroDbContext db) : CookieAuthenticationEvents
{
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        if (int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out int id))
        {
            var user = await db.Usuarios.AsNoTracking().Include(u => u.Rols).SingleOrDefaultAsync(u => u.Id == id);
            if (user is { Activo: true })
            {
                var roles = user.Rols.Where(r => r.Activo).Select(r => r.Nombre).ToHashSet(StringComparer.Ordinal);
                if (roles.Count > 0 && roles.SetEquals(context.Principal!.FindAll(ClaimTypes.Role).Select(c => c.Value))) return;
            }
        }
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
