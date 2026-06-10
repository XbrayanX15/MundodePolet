using System;
using System.Collections.Generic;

namespace MundodePolet.Models;

public partial class Cliente
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();
}
