using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WOW.Models;

public partial class Hero
{
    [Key]
    [StringLength(10)]
    public string CodigoHeroe { get; set; } = null!;

    [StringLength(50)]
    public string Nombre { get; set; } = null!;

    [StringLength(30)]
    public string Raza { get; set; } = null!;

    [StringLength(30)]
    public string Clase { get; set; } = null!;

    public DateTime FechaNacimiento { get; set; }

    [StringLength(50)]
    public string? Reino { get; set; }

    public string? Correo { get; set; }

    public int NivelPoder { get; set; }

    [StringLength(50)]
    public string? ArmaPrincipal { get; set; }

    [StringLength(100)]
    public string? Gremio { get; set; }

    [InverseProperty("HeroeCodigoHeroeNavigation")]
    public virtual ICollection<Misione> Misiones { get; set; } = new List<Misione>();
}
