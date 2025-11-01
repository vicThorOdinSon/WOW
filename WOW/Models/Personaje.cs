using System;
using System.Collections.Generic;

namespace WOW.Models;

public partial class Personaje
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int? Nivel { get; set; }

    public int RazaId { get; set; }

    public int ClaseId { get; set; }

    public int? GremioId { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual Clase Clase { get; set; } = null!;

    public virtual Gremio? Gremio { get; set; }

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();

    public virtual ICollection<Misione> Misiones { get; set; } = new List<Misione>();

    public virtual Raza Raza { get; set; } = null!;
}
