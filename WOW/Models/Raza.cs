using System;
using System.Collections.Generic;

namespace WOW.Models;

public partial class Raza
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int FaccionId { get; set; }

    public string? Descripcion { get; set; }

    public virtual Faccione Faccion { get; set; } = null!;

    public virtual ICollection<Personaje> Personajes { get; set; } = new List<Personaje>();
}
