using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Bistro.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Bistro.Web.Controllers;
[Authorize(Roles="Administrador")]
public class CategoriasController(BistroDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync());
    public async Task<IActionResult> Editar(int id = 0)
    {
        if (id == 0) return View(new CategoriaForm());
        var c = await db.Categorias.FindAsync(id);
        if (c == null) return NotFound();
        return View(new CategoriaForm{Id = c.Id, Nombre = c.Nombre, Activo = c.Activo});
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(CategoriaForm m)
    {
        m.Nombre = m.Nombre?.Trim() ?? "";
        if (m.Nombre.Length == 0) ModelState.AddModelError(nameof(m.Nombre), "Escribe un nombre.");
        if (await db.Categorias.AnyAsync(c => c.Nombre == m.Nombre && c.Id != m.Id)) ModelState.AddModelError(nameof(m.Nombre), "La categoría ya existe.");
        if (!m.Activo && await db.Productos.AnyAsync(p => p.CategoriaId == m.Id && p.Activo)) ModelState.AddModelError(nameof(m.Activo), "Desactiva primero los productos de esta categoría.");
        if (!ModelState.IsValid) return View(m);
        var c = m.Id == 0?new Categoria():await db.Categorias.FindAsync(m.Id);
        if (c == null) return NotFound();
        c.Nombre = m.Nombre;
        c.Activo = m.Activo;
        if (m.Id == 0) db.Categorias.Add(c);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "No se pudo guardar la categoría.");
            return View(m);
        }
        TempData["Aviso"] = "Categoría guardada.";
        return RedirectToAction(nameof(Index));
    }
}
