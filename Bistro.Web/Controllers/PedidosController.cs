using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
namespace Bistro.Web.Controllers;
[Authorize(Roles = "Administrador,Mesero")]
public class PedidosController(BistroDbContext db) : Controller
{
    private static readonly TimeSpan DuracionEstimada = TimeSpan.FromHours(2);
    private IQueryable<Pedido> EnCurso() => db.Pedidos.Where(p => p.Estado == "Abierto" || p.Estado == "Preparando" || p.Estado == "Listo" || p.Estado == "Entregado");
    private IActionResult Aviso(string mensaje, int? id = null)
    {
        TempData["Aviso"] = mensaje;
        return id.HasValue ? RedirectToAction(nameof(Detalle), new { id }) : RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Index()
    {
        ViewBag.Mesas = await db.Mesas.AsNoTracking().Where(m => m.Activa).OrderBy(m => m.Numero).ToListAsync();
        ViewBag.Ocupadas = (await EnCurso().Select(p => p.MesaId).ToListAsync()).ToHashSet();
        var ahora = DateTime.UtcNow;
        var limite = ahora.Add(DuracionEstimada);
        ViewBag.Reservadas = (await db.Reservas.Where(r => (r.Estado == "Pendiente" || r.Estado == "Confirmada") && r.Inicio <= ahora && r.Fin > ahora).Select(r => r.MesaId).ToListAsync()).ToHashSet();
        ViewBag.ReservasProximas = (await db.Reservas.Where(r => (r.Estado == "Pendiente" || r.Estado == "Confirmada") && r.Inicio > ahora && r.Inicio < limite).Select(r => r.MesaId).Distinct().ToListAsync()).ToHashSet();
        return View(await db.Pedidos.AsNoTracking().Include(p => p.Mesa).Include(p => p.Cliente).Include(p => p.DetallesPedidos).OrderByDescending(p => p.Id).ToListAsync());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Abrir(int mesaId, int? reservaId)
    {
        if (!ModelState.IsValid || !int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId)) return BadRequest();
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (!await db.Mesas.AnyAsync(m => m.Id == mesaId && m.Activa)) return Aviso("Mesa no disponible.");
        if (await EnCurso().AnyAsync(p => p.MesaId == mesaId)) return Aviso("La mesa ya tiene un pedido en curso.");
        var ahora = DateTime.UtcNow;
        var limite = ahora.Add(DuracionEstimada);
        var reservas = db.Reservas.Where(r => r.MesaId == mesaId && (r.Estado == "Pendiente" || r.Estado == "Confirmada") && r.Inicio <= ahora && r.Fin > ahora);
        Reserva? reserva = null;
        if (reservaId.HasValue)
        {
            reserva = await reservas.SingleOrDefaultAsync(r => r.Id == reservaId && r.Estado == "Confirmada");
            if (reserva == null || !await db.Clientes.AnyAsync(c => c.Id == reserva.ClienteId && c.Activo)) return Aviso("Reserva no disponible para atención.");
        }
        else if (await reservas.AnyAsync()) return Aviso("Mesa reservada. Confirma y atiende la reserva desde Reservaciones.");
        else if (await db.Reservas.AnyAsync(r => r.MesaId == mesaId && (r.Estado == "Pendiente" || r.Estado == "Confirmada") && r.Inicio > ahora && r.Inicio < limite)) return Aviso("La mesa tiene una reserva en las próximas dos horas. Selecciona otra mesa.");
        var pedido = new Pedido
        {
            MesaId = mesaId, UsuarioId = usuarioId, ClienteId = reserva?.ClienteId, Fecha = ahora, Estado = "Abierto"
        };
        db.Pedidos.Add(pedido);
        if (reserva != null) reserva.Estado = "Atendida";
        try
        {
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (DbUpdateException)
        {
            return Aviso("No fue posible abrir el pedido. Actualiza y revisa la disponibilidad.");
        }
        return RedirectToAction(nameof(Detalle), new { id = pedido.Id });
    }
    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await db.Pedidos.AsNoTracking().Include(p => p.Mesa).Include(p => p.Cliente).Include(p => p.DetallesPedidos).ThenInclude(d => d.Producto).SingleOrDefaultAsync(p => p.Id == id);
        if (pedido == null) return NotFound();
        ViewBag.Productos = await db.Productos.AsNoTracking().Where(p => p.Activo && p.Categoria.Activo && p.Precio > 0).Include(p => p.Categoria).OrderBy(p => p.Nombre).ToListAsync();
        return View(pedido);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Agregar(int id, int productoId, int cantidad, string? observaciones)
    {
        if (!ModelState.IsValid || cantidad < 1 || cantidad > 100 || observaciones?.Length > 300) return Aviso("Cantidad u observaciones inválidas.", id);
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (!await db.Pedidos.AnyAsync(p => p.Id == id && p.Estado == "Abierto")) return Aviso("Solo se editan pedidos abiertos.", id);
        var producto = await db.Productos.SingleOrDefaultAsync(p => p.Id == productoId && p.Activo && p.Categoria.Activo && p.Precio > 0);
        if (producto == null) return Aviso("Producto no disponible.", id);
        db.DetallesPedidos.Add(new DetallesPedido { PedidoId = id, ProductoId = producto.Id, Cantidad = cantidad, PrecioUnitario = producto.Precio, Observaciones = observaciones?.Trim() });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Aviso("Producto agregado.", id);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Modificar(int id, int detalleId, int cantidad, string? observaciones)
    {
        if (!ModelState.IsValid || cantidad < 0 || cantidad > 100 || observaciones?.Length > 300) return Aviso("Datos inválidos.", id);
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var detalle = await db.DetallesPedidos.SingleOrDefaultAsync(d => d.Id == detalleId && d.PedidoId == id && d.Pedido.Estado == "Abierto");
        if (detalle == null) return Aviso("No se puede modificar este detalle.", id);
        if (cantidad == 0) db.DetallesPedidos.Remove(detalle);
        else
        {
            detalle.Cantidad = cantidad;
            detalle.Observaciones = observaciones?.Trim();
        }
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Aviso("Pedido actualizado.", id);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Estado(int id, string estado)
    {
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var pedido = await db.Pedidos.Include(p => p.DetallesPedidos).SingleOrDefaultAsync(p => p.Id == id);
        if (pedido == null) return NotFound();
        if (pedido.Estado == "Abierto" && estado == "Preparando" && pedido.DetallesPedidos.Count > 0) pedido.Estado = estado;
        else if (pedido.Estado == "Abierto" && estado == "Cancelado") pedido.Estado = estado;
        else if (pedido.Estado == "Listo" && estado == "Entregado") pedido.Estado = estado;
        else return Aviso("Cambio de estado no permitido.", id);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Aviso("Estado actualizado.", id);
    }
}
