using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bistro.Web.Models.Entities;

public partial class Cliente
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(25)]
    public string? Telefono { get; set; }

    public bool Activo { get; set; }

    [InverseProperty("Cliente")]
    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    [InverseProperty("Cliente")]
    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
