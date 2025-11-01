using System;
using System.Collections.Generic;

namespace WOW.Models;

public partial class Clase
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? TipoRol { get; set; }

    public string? RecursoPrincipal { get; set; }

    public virtual ICollection<Personaje> Personajes { get; set; } = new List<Personaje>();
}
