using Bistro.Web.Data;
using Bistro.Web.Models.ViewModels;
using Bistro.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace Bistro.Web.Controllers;
public class AccountController(BistroDbContext db) : Controller
{
    [AllowAnonymous, HttpGet]
    public IActionResult Login() => User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Home") : View();

    [AllowAnonymous, HttpPost, EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await db.Usuarios.AsNoTracking().Include(u => u.Rols)
            .SingleOrDefaultAsync(u => u.NombreUsuario == model.NombreUsuario.Trim());
        bool valid = PasswordService.Verificar(model.Password, user?.PasswordSalt ?? new byte[32],
            user?.PasswordHash ?? new byte[32], user?.PasswordIteraciones ?? PasswordService.Iteraciones);
        var roles = user?.Rols.Where(r => r.Activo).Select(r => r.Nombre).ToList();
        if (user is null || !user.Activo || !valid || roles is null || roles.Count == 0)
        {
            ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
            return View(model);
        }
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.Id.ToString()), new(ClaimTypes.Name, user.Nombre) };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
        return RedirectToAction("Index", "Home");
    }
    [Authorize, HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
    [Authorize, HttpGet]
    public IActionResult AccessDenied() => View();
}
