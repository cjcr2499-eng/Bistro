using System.ComponentModel.DataAnnotations;
namespace Bistro.Web.Models.ViewModels;
public class CategoriaForm
{
    public int Id { get; set; }
    [Required, StringLength(80)]
    public string Nombre { get; set; } = "";
    public bool Activo { get; set; } = true;
}
public class ProductoForm
{
    public int Id { get; set; }
    [Range(1,int.MaxValue), Display(Name="Categoría")]
    public int CategoriaId { get; set; }
    [Required, StringLength(100)]
    public string Nombre { get; set; } = "";
    [StringLength(300), Display(Name="Descripción")]
    public string? Descripcion { get; set; }
    [Range(typeof(decimal),"0.01","9999999999.99")]
    public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;
}
