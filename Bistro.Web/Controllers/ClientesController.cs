using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Bistro.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace Bistro.Web.Controllers;
[Authorize(Roles="Administrador,Mesero")]
public class ClientesController(BistroDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q)
    {
        var query = db.Clientes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(c => c.Nombre.Contains(q) || (c.Telefono != null && c.Telefono.Contains(q)));
        ViewBag.Q = q;
        return View(await query.OrderBy(c => c.Nombre).ToListAsync());
    }
    public async Task<IActionResult> Editar(int id = 0)
    {
        if (id == 0) return View(new ClienteForm());
        var c = await db.Clientes.FindAsync(id);
        return c == null?NotFound():View(new ClienteForm{Id = c.Id, Nombre = c.Nombre, Telefono = c.Telefono, Activo = c.Activo});
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ClienteForm m)
    {
        if (!ModelState.IsValid) return View(m);
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var c = m.Id == 0?new Cliente():await db.Clientes.FindAsync(m.Id);
        if (c == null) return NotFound();
        if (!m.Activo && await db.Reservas.AnyAsync(r => r.ClienteId == m.Id && r.Fin>DateTime.UtcNow && (r.Estado == "Pendiente" || r.Estado == "Confirmada")))
        {
            ModelState.AddModelError(nameof(m.Activo), "El cliente tiene reservas vigentes.");
            return View(m);
        }
        c.Nombre = m.Nombre.Trim();
        c.Telefono = m.Telefono?.Trim();
        c.Activo = m.Activo;
        if (m.Id == 0) db.Clientes.Add(c);
        try
        {
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "No se pudo guardar el cliente.");
            return View(m);
        }
        TempData["Aviso"] = "Cliente guardado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
