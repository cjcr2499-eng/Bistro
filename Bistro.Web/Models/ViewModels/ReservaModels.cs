using System.ComponentModel.DataAnnotations;
namespace Bistro.Web.Models.ViewModels;
public class ClienteForm
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Nombre { get; set; } = "";
    [StringLength(25), Display(Name="Teléfono")]
    public string? Telefono { get; set; }
    public bool Activo { get; set; } = true;
}
public class ReservaForm
{
    public int Id { get; set; }
    [Range(1,int.MaxValue), Display(Name="Cliente")]
    public int ClienteId { get; set; }
    [Range(1,int.MaxValue), Display(Name="Mesa")]
    public int MesaId { get; set; }
    [Required]
    public DateTime? Inicio { get; set; }
    [Required]
    public DateTime? Fin { get; set; }
    [Range(1,100)]
    public int Personas { get; set; } = 2;
}
public static class HoraBistro
{
    public static DateTime Local(DateTime utc) => utc.AddHours(-6);
    public static DateTime Utc(DateTime local) => DateTime.SpecifyKind(local.AddHours(6), DateTimeKind.Utc);
}
