using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bistro.Web.Models.Entities;

[Index("Nombre", Name = "UQ__Roles__75E3EFCF5E31F2DE", IsUnique = true)]
public partial class Role
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    [ForeignKey("RolId")]
    [InverseProperty("Rols")]
    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
