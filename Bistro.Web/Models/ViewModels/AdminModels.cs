using System.ComponentModel.DataAnnotations;
namespace Bistro.Web.Models.ViewModels;
public class UsuarioForm
{
    public int Id { get; set; }
    [Required,StringLength(100)]
    public string Nombre { get; set; } = "";
    [Required,StringLength(50)]
    public string NombreUsuario { get; set; } = "";
    [StringLength(128,MinimumLength=12),DataType(DataType.Password)]
    public string? Password { get; set; }
    public bool Activo { get; set; } = true;
    public int[] RolIds { get; set; } = [];
}
public class RolForm
{
    public int Id { get; set; }
    [Required,StringLength(50)]
    public string Nombre { get; set; } = "";
    public bool Activo { get; set; } = true;
}
public record UsuarioFila(int Id, string Nombre, string NombreUsuario, bool Activo, string Roles);
public record DashboardModel(int Mesas, int Ocupadas, int Productos, int Pedidos, int Usuarios, decimal VentasHoy);
