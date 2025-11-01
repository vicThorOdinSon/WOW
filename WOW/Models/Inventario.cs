using System;
using System.Collections.Generic;

namespace WOW.Models;

public partial class Inventario
{
    public int Id { get; set; }

    public int PersonajeId { get; set; }

    public int ItemId { get; set; }

    public int? Cantidad { get; set; }

    public virtual Item Item { get; set; } = null!;

    public virtual Personaje Personaje { get; set; } = null!;
}
