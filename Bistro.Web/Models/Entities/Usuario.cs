using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bistro.Web.Models.Entities;

[Index("NombreUsuario", Name = "UQ__Usuarios__6B0F5AE076D4316A", IsUnique = true)]
public partial class Usuario
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(50)]
    public string NombreUsuario { get; set; } = null!;

    [MaxLength(32)]
    public byte[] PasswordHash { get; set; } = null!;

    [MaxLength(32)]
    public byte[] PasswordSalt { get; set; } = null!;

    public int PasswordIteraciones { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Usuario")]
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    [InverseProperty("Usuario")]
    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    [ForeignKey("UsuarioId")]
    [InverseProperty("Usuarios")]
    public virtual ICollection<Role> Rols { get; set; } = new List<Role>();
}
