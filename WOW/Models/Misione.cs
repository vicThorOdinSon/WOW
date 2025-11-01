using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WOW.Models;

[Index("HeroeCodigoHeroe", Name = "IX_Misiones_HeroeCodigoHeroe")]
public partial class Misione
{
    [Key]
    [StringLength(10)]
    public string CodigoMision { get; set; } = null!;

    [StringLength(100)]
    public string Titulo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int Dificultad { get; set; }

    public int Estado { get; set; }

    [StringLength(100)]
    public string? Recompensa { get; set; }

    public string? CodigoHeroe { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public DateTime? FechaLimite { get; set; }

    [StringLength(10)]
    public string? HeroeCodigoHeroe { get; set; }

    [ForeignKey("HeroeCodigoHeroe")]
    [InverseProperty("Misiones")]
    public virtual Hero? HeroeCodigoHeroeNavigation { get; set; }
}
