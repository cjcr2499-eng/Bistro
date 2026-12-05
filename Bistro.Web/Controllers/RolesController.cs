using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Bistro.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Bistro.Web.Controllers;
[Authorize(Roles="Administrador")]
public class RolesController(BistroDbContext db):Controller
{
    static bool Base(string nombre) => new[]
    {
        "Administrador", "Mesero", "Cocina", "Cajero"
    }
        .Contains(nombre, StringComparer.OrdinalIgnoreCase);
    public async Task<IActionResult> Index() => View(await db.Roles.AsNoTracking().OrderBy(r => r.Nombre).ToListAsync());
    public async Task<IActionResult> Editar(int id = 0)
    {
        if (id == 0)return View(new RolForm());
        var r = await db.Roles.FindAsync(id);
        if (r == null)return NotFound();
        if (Base(r.Nombre))return Forbid();
        return View(new RolForm{Id = r.Id, Nombre = r.Nombre, Activo = r.Activo});
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(RolForm m)
    {
        m.Nombre = m.Nombre?.Trim() ?? "";
        if (m.Nombre.Length == 0 || Base(m.Nombre))ModelState.AddModelError("Nombre", "Nombre vacío o reservado.");
        if (await db.Roles.AnyAsync(r => r.Nombre == m.Nombre && r.Id != m.Id))ModelState.AddModelError("Nombre", "El rol ya existe.");
        if (!ModelState.IsValid)return View(m);
        Role r;
        if (m.Id == 0)
        {
            r = new Role();
            db.Roles.Add(r);
        }
        else
        {
            var found = await db.Roles.FindAsync(m.Id);
            if (found == null)return NotFound();
            if (Base(found.Nombre))return Forbid();
            r = found;
        }
        r.Nombre = m.Nombre;
        r.Activo = m.Activo;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "No fue posible guardar el rol.");
            return View(m);
        }
        TempData["Aviso"] = "Rol guardado.";
        return RedirectToAction(nameof(Index));
    }
}
