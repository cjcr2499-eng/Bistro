using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bistro.Web.Models.Entities;

[Table("DetallesPedido")]
public partial class DetallesPedido
{
    [Key]
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal PrecioUnitario { get; set; }

    [StringLength(300)]
    public string? Observaciones { get; set; }

    [ForeignKey("PedidoId")]
    [InverseProperty("DetallesPedidos")]
    public virtual Pedido Pedido { get; set; } = null!;

    [ForeignKey("ProductoId")]
    [InverseProperty("DetallesPedidos")]
    public virtual Producto Producto { get; set; } = null!;
}
