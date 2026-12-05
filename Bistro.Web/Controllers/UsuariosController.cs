using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Bistro.Web.Models.ViewModels;
using Bistro.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace Bistro.Web.Controllers;
[Authorize(Roles="Administrador")]
public class UsuariosController(BistroDbContext db) : Controller
{
    int Actual => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public async Task<IActionResult> Index(string? q)
    {
        var query = db.Usuarios
            .AsNoTracking()
            .Include(x => x.Rols)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(x =>
            x.Nombre.Contains(q) ||
            x.NombreUsuario.Contains(q));
        }
        var rows = await query
            .OrderBy(x => x.Nombre)
            .ToListAsync();
        var usuarios = rows.Select(x => new UsuarioFila(
        x.Id,
        x.Nombre,
        x.NombreUsuario,
        x.Activo,
        string.Join(", ", x.Rols
            .Where(r => r.Activo)
            .Select(r => r.Nombre))
        )).ToList();
        return View(usuarios);
    }
    public async Task<IActionResult> Editar(int id = 0)
    {
        var u = id == 0?null:await db.Usuarios.AsNoTracking().Include(x => x.Rols).SingleOrDefaultAsync(x => x.Id == id);
        if (id != 0 && u == null)return NotFound();
        return await Form(u == null?new UsuarioForm():new UsuarioForm{Id = u.Id, Nombre = u.Nombre, NombreUsuario = u.NombreUsuario, Activo = u.Activo, RolIds = u.Rols.Select(r => r.Id).ToArray()});
    }
    async Task<IActionResult> Form(UsuarioForm m)
    {
        ViewBag.Roles = await db.Roles.AsNoTracking().Where(r => r.Activo).OrderBy(r => r.Nombre).ToListAsync();
        return View("Editar", m);
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(UsuarioForm m)
    {
        m.Nombre = m.Nombre?.Trim() ?? "";
        m.NombreUsuario = m.NombreUsuario?.Trim() ?? "";
        if (m.Nombre.Length == 0 || m.NombreUsuario.Length == 0)ModelState.AddModelError("", "Completa los nombres.");
        if (m.Id == 0 && string.IsNullOrWhiteSpace(m.Password))ModelState.AddModelError("Password", "La contraseña inicial es obligatoria.");
        if (m.Id != 0 && m.Password != null)ModelState.AddModelError("", "No se permite restablecer contraseñas.");
        if (await db.Usuarios.AnyAsync(x => x.NombreUsuario == m.NombreUsuario && x.Id != m.Id))ModelState.AddModelError("NombreUsuario", "El usuario ya existe.");
        var roles = await db.Roles.Where(r => r.Activo && m.RolIds.Contains(r.Id)).ToListAsync();
        if (roles.Count == 0 || roles.Count != m.RolIds.Distinct().Count())ModelState.AddModelError("", "Selecciona roles activos válidos.");
        if (m.Id == Actual && (!m.Activo || !roles.Any(r => r.Nombre == "Administrador")))ModelState.AddModelError("", "No puedes quitar tu propio acceso administrativo.");
        if (!ModelState.IsValid)return await Form(m);
        Usuario u;
        if (m.Id == 0)
        {
            var p = PasswordService.Crear(m.Password!);
            u = new Usuario
            {
                PasswordHash = p.Hash, PasswordSalt = p.Salt, PasswordIteraciones = p.Iteraciones
            };
            db.Usuarios.Add(u);
        }
        else
        {
            var found = await db.Usuarios.Include(x => x.Rols).SingleOrDefaultAsync(x => x.Id == m.Id);
            if (found == null)return NotFound();
            u = found;
            u.Rols.Clear();
        }
        u.Nombre = m.Nombre;
        u.NombreUsuario = m.NombreUsuario;
        u.Activo = m.Activo;
        foreach (var r in roles)u.Rols.Add(r);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "No fue posible guardar. Revisa que el usuario sea único.");
            return await Form(m);
        }
        TempData["Aviso"] = "Usuario guardado.";
        return RedirectToAction(nameof(Index));
    }
}
