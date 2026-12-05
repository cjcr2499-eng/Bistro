using Bistro.Web.Data;
using Bistro.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace Bistro.Web.Controllers;

[Authorize(Roles = "Administrador,Cajero")]
public class ReportesController(BistroDbContext db) : Controller
{
    private static readonly CultureInfo Cr = CultureInfo.GetCultureInfo("es-CR");

    private async Task<ReporteModel?> Cargar(DateTime? desde, DateTime? hasta)
    {
        var hoy = DateTime.UtcNow.AddHours(-6).Date;
        var inicio = (desde ?? hoy.AddDays(-6)).Date;
        var fin = (hasta ?? hoy).Date;
        if (!ModelState.IsValid || inicio > fin || (fin - inicio).TotalDays > 365 ||
            inicio.Year < 2000 || fin.Year > 2099) return null;
        var utcInicio = inicio.AddHours(6);
        var utcFin = fin.AddDays(1).AddHours(6);
        var consulta = db.Pagos.AsNoTracking().Where(p => p.Fecha >= utcInicio && p.Fecha < utcFin);
        var pagos = await consulta.Select(p => new { p.Fecha, p.Monto, p.Metodo }).ToListAsync();
        var porDia = pagos.GroupBy(p => p.Fecha.AddHours(-6).Date)
            .ToDictionary(g => g.Key, g => new VentaDia(g.Key, g.Sum(p => p.Monto), g.Count()));
        var dias = Enumerable.Range(0, (fin - inicio).Days + 1)
            .Select(i => inicio.AddDays(i))
            .Select(d => porDia.TryGetValue(d, out var v) ? v : new VentaDia(d, 0, 0)).ToList();
        var metodos = pagos.GroupBy(p => p.Metodo)
            .Select(g => new VentaMetodo(g.Key, g.Sum(p => p.Monto), g.Count()))
            .OrderByDescending(x => x.Total).ToList();
        var ranking = await db.Set<Bistro.Web.Models.Entities.DetallesPedido>().AsNoTracking()
            .Where(d => consulta.Any(p => p.PedidoId == d.PedidoId))
            .GroupBy(d => new { d.ProductoId, d.Producto.Nombre })
            .Select(g => new
            {
                Id = g.Key.ProductoId,
                Nombre = g.Key.Nombre,
                Cantidad = g.Sum(d => (long)d.Cantidad),
                Total = g.Sum(d => d.Cantidad * d.PrecioUnitario)
            })
            .OrderByDescending(p => p.Cantidad)
            .ThenBy(p => p.Id)
            .Take(10)
            .ToListAsync();
        var productos = ranking.Select(p => new VentaProducto(
            p.Id, p.Nombre, p.Cantidad, p.Total)).ToList();
        return new ReporteModel(inicio, fin, pagos.Sum(p => p.Monto), pagos.Count, dias, metodos, productos);
    }

    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
    {
        var reporte = await Cargar(desde, hasta);
        if (reporte is null)
        {
            TempData["Aviso"] = "Selecciona un intervalo válido de hasta 366 días (años 2000–2099).";
            return RedirectToAction(nameof(Index));
        }
        return View(reporte);
    }

    public async Task<IActionResult> Exportar(DateTime? desde, DateTime? hasta)
    {
        var r = await Cargar(desde, hasta);
        if (r is null) return BadRequest("Intervalo inválido.");
        var csv = new StringBuilder("Fecha;Pedidos cobrados;Ventas CRC\r\n");
        foreach (var d in r.Dias)
            csv.AppendLine($"{d.Dia:yyyy-MM-dd};{d.Cantidad};{d.Total.ToString("F2", Cr)}");
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"Bistro-ventas-{r.Desde:yyyyMMdd}-{r.Hasta:yyyyMMdd}.csv");
    }
}
