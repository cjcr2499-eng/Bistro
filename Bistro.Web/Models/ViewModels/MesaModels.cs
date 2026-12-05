using System.ComponentModel.DataAnnotations;
namespace Bistro.Web.Models.ViewModels;

public record MesaFila(int Id, int Numero, int Capacidad, bool Activa, string Estado);
public class MesaForm
{
    public int Id { get; set; }
    [Display(Name="Número de mesa"), Range(1, int.MaxValue)]
    public int Numero { get; set; }
    [Range(1, int.MaxValue)]
    public int Capacidad { get; set; } = 4;
    public bool Activa { get; set; } = true;
}
