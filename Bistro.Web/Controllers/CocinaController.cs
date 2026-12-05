using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bistro.Web.Controllers;

[Authorize(Roles = "Administrador,Cocina")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CocinaController(BistroDbContext db) : Controller
{
    private Task<List<Pedido>> Consultar() => db.Pedidos.AsNoTracking()
        .Where(p => p.Estado == "Preparando" || p.Estado == "Listo")
        .Include(p => p.Mesa)
        .Include(p => p.DetallesPedidos).ThenInclude(d => d.Producto)
        .OrderBy(p => p.Fecha).ThenBy(p => p.Id).ToListAsync();

    public async Task<IActionResult> Index() => View(await Consultar());

    [HttpGet]
    public async Task<IActionResult> Pendientes() => PartialView("_Pedidos", await Consultar());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarcarListo(int id)
    {
        if (!ModelState.IsValid || id <= 0) return BadRequest();
        var filas = await db.Pedidos.Where(p => p.Id == id && p.Estado == "Preparando")
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Estado, "Listo"));
        TempData["Aviso"] = filas == 1 ? "Pedido listo para entregar." : "El pedido ya cambió de estado o no existe.";
        return RedirectToAction(nameof(Index));
    }
}
