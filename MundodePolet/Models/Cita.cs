using System;
using System.Collections.Generic;

namespace MundodePolet.Models;

public partial class Cita
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public int ServicioId { get; set; }

    public int HorarioId { get; set; }

    public string? Estado { get; set; }

    public string? DescripcionCliente { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual Horario Horario { get; set; } = null!;

    public virtual Servicio Servicio { get; set; } = null!;
}
