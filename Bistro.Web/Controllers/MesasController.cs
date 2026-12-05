using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Bistro.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Bistro.Web.Controllers;

[Authorize(Roles = "Administrador,Mesero")]
public class MesasController(BistroDbContext db) : Controller
{
    private IQueryable<Pedido> PedidosEnCurso() => db.Pedidos.Where(p =>
        p.Estado == "Abierto" || p.Estado == "Preparando" ||
        p.Estado == "Listo" || p.Estado == "Entregado");

    private IQueryable<Reserva> ReservasVigentes(DateTime ahora) => db.Reservas.Where(r =>
        (r.Estado == "Pendiente" || r.Estado == "Confirmada") && r.Fin > ahora);

    public async Task<IActionResult> Index(string? estado)
    {
        var ahora = DateTime.UtcNow;
        var mesas = await db.Mesas.AsNoTracking().OrderBy(m => m.Numero).ToListAsync();
        var ocupadas = (await PedidosEnCurso().Select(p => p.MesaId).Distinct().ToListAsync()).ToHashSet();
        var reservadas = (await ReservasVigentes(ahora).Where(r => r.Inicio <= ahora)
            .Select(r => r.MesaId).Distinct().ToListAsync()).ToHashSet();
        var filas = mesas.Select(m => new MesaFila(m.Id, m.Numero, m.Capacidad, m.Activa,
            !m.Activa ? "Inactiva" : ocupadas.Contains(m.Id) ? "Ocupada" :
            reservadas.Contains(m.Id) ? "Reservada" : "Disponible")).ToList();
        ViewBag.Total = filas.Count;
        ViewBag.Disponibles = filas.Count(m => m.Estado == "Disponible");
        ViewBag.Ocupadas = filas.Count(m => m.Estado == "Ocupada");
        ViewBag.Reservadas = filas.Count(m => m.Estado == "Reservada");
        ViewBag.Estado = estado;
        return View(string.IsNullOrEmpty(estado) ? filas : filas.Where(m => m.Estado == estado).ToList());
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Editar(int id = 0)
    {
        if (id == 0) return View(new MesaForm());
        var mesa = await db.Mesas.FindAsync(id);
        if (mesa == null) return NotFound();
        return View(new MesaForm { Id = mesa.Id, Numero = mesa.Numero, Capacidad = mesa.Capacidad, Activa = mesa.Activa });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Editar(MesaForm m)
    {
        if (!ModelState.IsValid) return View(m);
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var mesa = m.Id == 0 ? new Mesa() : await db.Mesas.FindAsync(m.Id);
        if (mesa == null) return NotFound();
        if (await db.Mesas.AnyAsync(x => x.Numero == m.Numero && x.Id != m.Id))
            ModelState.AddModelError(nameof(m.Numero), "Ya existe una mesa con ese número.");
        if (m.Id != 0)
        {
            var ahora = DateTime.UtcNow;
            var tienePedido = await PedidosEnCurso().AnyAsync(p => p.MesaId == m.Id);
            var reservas = ReservasVigentes(ahora).Where(r => r.MesaId == m.Id);
            if (!m.Activa && (tienePedido || await reservas.AnyAsync()))
                ModelState.AddModelError(nameof(m.Activa), "No puedes desactivar una mesa con pedidos en curso o reservas vigentes.");
            if (m.Capacidad < mesa.Capacidad && (tienePedido || await reservas.AnyAsync(r => r.Personas > m.Capacidad)))
                ModelState.AddModelError(nameof(m.Capacidad), "La capacidad no puede reducirse mientras afecte a pedidos o reservas vigentes.");
        }
        if (!ModelState.IsValid) return View(m);
        mesa.Numero = m.Numero;
        mesa.Capacidad = m.Capacidad;
        mesa.Activa = m.Activa;
        if (m.Id == 0) db.Mesas.Add(mesa);
        try
        {
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "No fue posible guardar la mesa. Revisa el número e inténtalo nuevamente.");
            return View(m);
        }
        TempData["Aviso"] = "Mesa guardada correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
