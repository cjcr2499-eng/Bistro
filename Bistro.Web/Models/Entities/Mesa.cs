using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bistro.Web.Models.Entities;

[Index("Numero", Name = "UQ__Mesas__7E532BC607C93B4F", IsUnique = true)]
public partial class Mesa
{
    [Key]
    public int Id { get; set; }

    public int Numero { get; set; }

    public int Capacidad { get; set; }

    public bool Activa { get; set; }

    [InverseProperty("Mesa")]
    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    [InverseProperty("Mesa")]
    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
