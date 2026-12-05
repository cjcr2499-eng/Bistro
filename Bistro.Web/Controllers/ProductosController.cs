using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Bistro.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace Bistro.Web.Controllers;
[Authorize(Roles="Administrador")]
public class ProductosController(BistroDbContext db, IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Index(string? q, int? categoriaId, string? modo)
    {
        var query = db.Productos.AsNoTracking().Include(p => p.Categoria).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(p => p.Nombre.Contains(q));
        if (categoriaId.HasValue && categoriaId>0) query = query.Where(p => p.CategoriaId == categoriaId);
        ViewBag.Categorias = new SelectList(await db.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre", categoriaId);
        ViewBag.Q = q;
        ViewBag.Modo = modo == "tabla"?"tabla":"catalogo";
        var rows = await query.OrderBy(p => p.Nombre).ToListAsync();
        ViewBag.Fotos = rows.Where(p => System.IO.File.Exists(Path.Combine(env.WebRootPath, "images", "menu", p.Id+".jpg"))).Select(p => p.Id).ToHashSet();
        return View(rows);
    }
    private async Task CargarCategorias(int selected) => ViewBag.Categorias = new SelectList(await db.Categorias.AsNoTracking().Where(c => c.Activo || c.Id == selected).OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre", selected);
    public async Task<IActionResult> Editar(int id = 0)
    {
        if (id == 0)
        {
            await CargarCategorias(0);
            return View(new ProductoForm());
        }
        var p = await db.Productos.FindAsync(id);
        if (p == null)return NotFound();
        await CargarCategorias(p.CategoriaId);
        return View(new ProductoForm{Id = p.Id, CategoriaId = p.CategoriaId, Nombre = p.Nombre, Descripcion = p.Descripcion, Precio = p.Precio, Activo = p.Activo});
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ProductoForm m)
    {
        m.Nombre = m.Nombre?.Trim() ?? "";
        m.Descripcion = m.Descripcion?.Trim();
        if (m.Nombre.Length == 0)ModelState.AddModelError(nameof(m.Nombre), "Escribe un nombre.");
        if (!await db.Categorias.AnyAsync(c => c.Id == m.CategoriaId && (c.Activo || !m.Activo)))ModelState.AddModelError(nameof(m.CategoriaId), "Selecciona una categoría válida y activa para un producto disponible.");
        if (decimal.Round(m.Precio, 2) != m.Precio)ModelState.AddModelError(nameof(m.Precio), "Usa hasta dos decimales.");
        if (!ModelState.IsValid)
        {
            await CargarCategorias(m.CategoriaId);
            return View(m);
        }
        var p = m.Id == 0?new Producto():await db.Productos.FindAsync(m.Id);
        if (p == null)return NotFound();
        p.Nombre = m.Nombre;
        p.Descripcion = m.Descripcion;
        p.CategoriaId = m.CategoriaId;
        p.Precio = m.Precio;
        p.Activo = m.Activo;
        if (m.Id == 0)db.Productos.Add(p);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "No se pudo guardar el producto.");
            await CargarCategorias(m.CategoriaId);
            return View(m);
        }
        TempData["Aviso"] = "Producto guardado.";
        return RedirectToAction(nameof(Index));
    }
}
