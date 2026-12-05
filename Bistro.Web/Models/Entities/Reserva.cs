using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bistro.Web.Models.Entities;

[Index("MesaId", "Inicio", "Fin", Name = "IX_Reservas_Mesa_Fecha")]
public partial class Reserva
{
    [Key]
    public int Id { get; set; }

    public int MesaId { get; set; }

    public int ClienteId { get; set; }

    public DateTime Inicio { get; set; }

    public DateTime Fin { get; set; }

    public int Personas { get; set; }

    [StringLength(20)]
    public string Estado { get; set; } = null!;

    [ForeignKey("ClienteId")]
    [InverseProperty("Reservas")]
    public virtual Cliente Cliente { get; set; } = null!;

    [ForeignKey("MesaId")]
    [InverseProperty("Reservas")]
    public virtual Mesa Mesa { get; set; } = null!;
}
