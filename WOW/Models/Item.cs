using System;
using System.Collections.Generic;

namespace WOW.Models;

public partial class Item
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Tipo { get; set; }

    public string? Calidad { get; set; }

    public int? Valor { get; set; }

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();
}
