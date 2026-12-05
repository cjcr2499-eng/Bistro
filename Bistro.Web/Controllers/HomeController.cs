using Bistro.Web.Data;
using Bistro.Web.Models;
using Bistro.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace Bistro.Web.Controllers;
[Authorize]
public class HomeController(BistroDbContext db):Controller
{
    public async Task<IActionResult> Index()
    {
        var hoy = DateTime.UtcNow.AddHours(-6).Date.AddHours(6);
        var abiertos = db.Pedidos.Where(p => p.Estado == "Abierto" || p.Estado == "Preparando" || p.Estado == "Listo" || p.Estado == "Entregado");
        var admin = User.IsInRole("Administrador");
        var caja = admin || User.IsInRole("Cajero");
        return View(new DashboardModel(await db.Mesas.CountAsync(m => m.Activa), await abiertos.Select(p => p.MesaId).Distinct().CountAsync(), await db.Productos.CountAsync(p => p.Activo), await abiertos.CountAsync(), admin?await db.Usuarios.CountAsync(u => u.Activo):0, caja?await db.Pagos.Where(p => p.Fecha >= hoy && p.Fecha<hoy.AddDays(1)).SumAsync(p => (decimal?)p.Monto) ?? 0:0));
    }
    [Authorize(Roles="Administrador")]
    public IActionResult Administracion() => View();
    [AllowAnonymous,ResponseCache(Duration=0,Location=ResponseCacheLocation.None,NoStore=true)]
    public IActionResult Error() => View(new ErrorViewModel{RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier});
}
