using System;
using System.Collections.Generic;

namespace WOW.Models;

public partial class Faccione
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Gremio> Gremios { get; set; } = new List<Gremio>();

    public virtual ICollection<Raza> Razas { get; set; } = new List<Raza>();
}
