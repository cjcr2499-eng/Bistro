namespace Bistro.Web.Models.ViewModels;

public record VentaDia(DateTime Dia, decimal Total, int Cantidad);
public record VentaMetodo(string Metodo, decimal Total, int Cantidad);
public record VentaProducto(int Id, string Nombre, long Cantidad, decimal Total);
public record ReporteModel(DateTime Desde, DateTime Hasta, decimal Total, int Cantidad,
    IReadOnlyList<VentaDia> Dias, IReadOnlyList<VentaMetodo> Metodos,
    IReadOnlyList<VentaProducto> Productos)
{
    public decimal TicketPromedio => Cantidad == 0 ? 0 : Total / Cantidad;
}
