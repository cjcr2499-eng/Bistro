using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bistro.Web.Models.Entities;

[Index("PedidoId", Name = "UQ__Pagos__09BA1431B1A42687", IsUnique = true)]
public partial class Pago
{
    [Key]
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public int UsuarioId { get; set; }

    [Column(TypeName = "decimal(14, 2)")]
    public decimal Monto { get; set; }

    [StringLength(20)]
    public string Metodo { get; set; } = null!;

    public DateTime Fecha { get; set; }

    [ForeignKey("PedidoId")]
    [InverseProperty("Pago")]
    public virtual Pedido Pedido { get; set; } = null!;

    [ForeignKey("UsuarioId")]
    [InverseProperty("Pagos")]
    public virtual Usuario Usuario { get; set; } = null!;
}
