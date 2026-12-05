using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bistro.Web.Models.Entities;

[Index("Fecha", Name = "IX_Pedidos_Fecha")]
public partial class Pedido
{
    [Key]
    public int Id { get; set; }

    public int MesaId { get; set; }

    public int UsuarioId { get; set; }

    public int? ClienteId { get; set; }

    public DateTime Fecha { get; set; }

    [StringLength(20)]
    public string Estado { get; set; } = null!;

    [ForeignKey("ClienteId")]
    [InverseProperty("Pedidos")]
    public virtual Cliente? Cliente { get; set; }

    [InverseProperty("Pedido")]
    public virtual ICollection<DetallesPedido> DetallesPedidos { get; set; } = new List<DetallesPedido>();

    [ForeignKey("MesaId")]
    [InverseProperty("Pedidos")]
    public virtual Mesa Mesa { get; set; } = null!;

    [InverseProperty("Pedido")]
    public virtual Pago? Pago { get; set; }

    [ForeignKey("UsuarioId")]
    [InverseProperty("Pedidos")]
    public virtual Usuario Usuario { get; set; } = null!;
}
