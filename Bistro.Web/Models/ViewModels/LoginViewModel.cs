using System.ComponentModel.DataAnnotations;
namespace Bistro.Web.Models.ViewModels;
public class LoginViewModel
{
    [Required(ErrorMessage = "Ingresa tu usuario.")]
    [StringLength(50)]
    [Display(Name = "Usuario")]
    public string NombreUsuario { get; set; } = "";
    [Required(ErrorMessage = "Ingresa tu contraseña.")]
    [StringLength(128)]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = "";
}
