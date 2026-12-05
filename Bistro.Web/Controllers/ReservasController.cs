using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Bistro.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace Bistro.Web.Controllers;
[Authorize(Roles="Administrador,Mesero")]
public class ReservasController(BistroDbContext db) : Controller
{
    private IQueryable<Reserva> Vigentes() => db.Reservas.Where(r => r.Estado == "Pendiente" || r.Estado == "Confirmada");
    public async Task<IActionResult> Index(DateTime? fecha, string? estado)
    {
        var q = db.Reservas.AsNoTracking().Include(r => r.Cliente).Include(r => r.Mesa).AsQueryable();
        if (fecha.HasValue)
        {
            var desde = HoraBistro.Utc(fecha.Value.Date);
            var hasta = desde.AddDays(1);
            q = q.Where(r => r.Inicio<hasta && r.Fin>desde);
        }
        if (!string.IsNullOrEmpty(estado)) q = q.Where(r => r.Estado == estado);
        ViewBag.Fecha = fecha?.ToString("yyyy-MM-dd");
        ViewBag.Estado = estado;
        return View(await q.OrderByDescending(r => r.Inicio).ToListAsync());
    }
    private async Task Cargar(ReservaForm m)
    {
        ViewBag.Clientes = new SelectList(await db.Clientes.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(), "Id", "Nombre", m.ClienteId);
        var mesas = await db.Mesas.Where(x => x.Activa).OrderBy(x => x.Numero).ToListAsync();
        ViewBag.Mesas = new SelectList(mesas.Select(x => new {x.Id, Nombre = $"Mesa {x.Numero} · {x.Capacidad} personas"}), "Id", "Nombre", m.MesaId);
    }
    public async Task<IActionResult> Editar(int id = 0)
    {
        var inicio = HoraBistro.Local(DateTime.UtcNow).AddMinutes(30);
        inicio = new DateTime(inicio.Year, inicio.Month, inicio.Day, inicio.Hour, inicio.Minute, 0);
        var m = new ReservaForm
        {
            Inicio = inicio, Fin = inicio.AddHours(2)
        };
        if (id != 0)
        {
            var r = await Vigentes().AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
            if (r == null)return NotFound();
            m = new ReservaForm
            {
                Id = r.Id, ClienteId = r.ClienteId, MesaId = r.MesaId, Inicio = HoraBistro.Local(r.Inicio), Fin = HoraBistro.Local(r.Fin), Personas = r.Personas
            };
        }
        await Cargar(m);
        return View(m);
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ReservaForm m)
    {
        if (!ModelState.IsValid)
        {
            await Cargar(m);
            return View(m);
        }
        var inicio = HoraBistro.Utc(m.Inicio!.Value);
        var fin = HoraBistro.Utc(m.Fin!.Value);
        var ahora = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var r = m.Id == 0?new Reserva
        {
            Estado = "Pendiente"
        }
        :await Vigentes().SingleOrDefaultAsync(x => x.Id == m.Id);
        if (r == null)return NotFound();
        var mesa = await db.Mesas.FindAsync(m.MesaId);
        if (mesa == null || !mesa.Activa)ModelState.AddModelError(nameof(m.MesaId), "Selecciona una mesa activa.");
        else if(m.Personas>mesa.Capacidad)ModelState.AddModelError(nameof(m.Personas), "La capacidad de la mesa es insuficiente.");
        if (!await db.Clientes.AnyAsync(c => c.Id == m.ClienteId && c.Activo))ModelState.AddModelError(nameof(m.ClienteId), "Selecciona un cliente activo.");
        if (fin <= inicio || fin <= ahora || (m.Id == 0 && inicio<ahora))ModelState.AddModelError(nameof(m.Fin), "Selecciona un intervalo válido que no haya finalizado.");
        if (await Vigentes().AnyAsync(x => x.Id != m.Id && x.MesaId == m.MesaId && x.Inicio<fin && x.Fin>inicio))ModelState.AddModelError(nameof(m.MesaId), "La mesa ya tiene una reserva que coincide con ese horario.");
        if (inicio<ahora.AddHours(2) && await db.Pedidos.AnyAsync(p => p.MesaId == m.MesaId && (p.Estado == "Abierto" || p.Estado == "Preparando" || p.Estado == "Listo" || p.Estado == "Entregado")))ModelState.AddModelError(nameof(m.MesaId), "La mesa está ocupada y la reserva comienza dentro del margen de dos horas. Selecciona otra mesa u horario.");
        if (!ModelState.IsValid)
        {
            await Cargar(m);
            return View(m);
        }
        r.MesaId = m.MesaId;
        r.ClienteId = m.ClienteId;
        r.Inicio = inicio;
        r.Fin = fin;
        r.Personas = m.Personas;
        if (m.Id == 0)db.Reservas.Add(r);
        try
        {
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "No se pudo guardar la reserva. Intenta nuevamente.");
            await Cargar(m);
            return View(m);
        }
        TempData["Aviso"] = "Reserva guardada correctamente.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Estado(int id, string estado)
    {
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var r = await Vigentes().SingleOrDefaultAsync(x => x.Id == id);
        if (r == null)return NotFound();
        if (estado == "Confirmada" && r.Estado == "Pendiente" && r.Fin>DateTime.UtcNow)r.Estado = estado;
        else if(estado == "Cancelada")r.Estado = estado;
        else return BadRequest();
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        TempData["Aviso"] = "Estado actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
