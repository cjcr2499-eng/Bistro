using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
using System.Globalization;
using Microsoft.Data.SqlClient;
namespace Bistro.Web.Controllers;
[Authorize(Roles = "Administrador,Cajero")]
public class PagosController(BistroDbContext db) : Controller
{
    private IQueryable<Pedido> Pendientes() => db.Pedidos.Where(p => p.Estado == "Entregado" && p.Pago == null);
    private IQueryable<Pedido> ConDetalle() => db.Pedidos.AsNoTracking().Include(p => p.Mesa).Include(p => p.Cliente).Include(p => p.DetallesPedidos).ThenInclude(d => d.Producto);
    public async Task<IActionResult> Index()
    {
        ViewBag.Historial = await db.Pagos.AsNoTracking().Include(p => p.Pedido).ThenInclude(p => p.Mesa).Include(p => p.Usuario).OrderByDescending(p => p.Id).ToListAsync();
        return View(await Pendientes().AsNoTracking().Include(p => p.Mesa).Include(p => p.DetallesPedidos).OrderBy(p => p.Fecha).ToListAsync());
    }
    public async Task<IActionResult> Cobrar(int id)
    {
        var pedido = await ConDetalle().SingleOrDefaultAsync(p => p.Id == id);
        if (pedido == null) return NotFound();
        if (pedido.Estado != "Entregado" || await db.Pagos.AnyAsync(p => p.PedidoId == id))
        {
            TempData["Aviso"] = "El pedido no está disponible para cobro.";
            return RedirectToAction(nameof(Index));
        }
        return View(pedido);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(int id, string metodo, string? recibido)
    {
        if (!ModelState.IsValid || !int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId)) return BadRequest();
        IActionResult Error(string mensaje)
        {
            TempData["Aviso"] = mensaje;
            return RedirectToAction(nameof(Cobrar), new { id });
        }
        if (metodo is not ("Efectivo" or "Tarjeta" or "SINPE")) return Error("Método de pago inválido.");
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var pedido = await db.Pedidos.Include(p => p.DetallesPedidos).SingleOrDefaultAsync(p => p.Id == id);
            if (pedido == null) return NotFound();
            if (pedido.Estado != "Entregado" || await db.Pagos.AnyAsync(p => p.PedidoId == id)) return Error("El pedido ya fue cobrado o no está entregado.");
            var total = pedido.DetallesPedidos.Sum(d => d.Cantidad * d.PrecioUnitario);
            if (total <= 0 || total > 999999999999.99m) return Error("El total no es válido para cobro.");
            decimal cambio = 0;
            if (metodo == "Efectivo")
            {
                if (!decimal.TryParse(recibido, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var efectivo) || efectivo < total || efectivo > 999999999999.99m || decimal.Round(efectivo, 2) != efectivo)
                return Error("Ingresa un monto recibido válido, igual o superior al total, con máximo dos decimales.");
                cambio = efectivo - total;
            }
            var pago = new Pago
            {
                PedidoId = id, UsuarioId = usuarioId, Monto = total, Metodo = metodo, Fecha = DateTime.UtcNow
            };
            db.Pagos.Add(pago);
            pedido.Estado = "Pagado";
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            if (metodo == "Efectivo") TempData["Cambio"] = cambio.ToString("N2");
            return RedirectToAction(nameof(Comprobante), new { id = pago.Id });
        }
        catch (DbUpdateException)
        {
            return Error("No se pudo registrar el pago. Verifica si ya fue cobrado.");
        }
        catch (SqlException)
        {
            return Error("No se pudo completar el cobro. Revisa el historial antes de reintentar.");
        }
    }
    public async Task<IActionResult> Comprobante(int id)
    {
        var pago = await db.Pagos.AsNoTracking().Include(p => p.Usuario).Include(p => p.Pedido).ThenInclude(p => p.Mesa).Include(p => p.Pedido).ThenInclude(p => p.DetallesPedidos).ThenInclude(d => d.Producto).SingleOrDefaultAsync(p => p.Id == id);
        return pago == null ? NotFound() : View(pago);
    }
}
