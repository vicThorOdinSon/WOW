using System;
using System.Collections.Generic;

namespace WOW.Models;

public partial class Gremio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Reino { get; set; } = null!;

    public string MaestroGremio { get; set; } = null!;

    public DateOnly FechaFundacion { get; set; }

    public int FaccionId { get; set; }

    public virtual Faccione Faccion { get; set; } = null!;

    public virtual ICollection<Personaje> Personajes { get; set; } = new List<Personaje>();
}
