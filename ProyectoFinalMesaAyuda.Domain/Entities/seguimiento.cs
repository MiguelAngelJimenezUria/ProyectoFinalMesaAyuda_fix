using System;
using System.Collections.Generic;

namespace ProyectoFinalMesaAyuda.Infrastructure;

public partial class seguimiento
{
    public int seguimiento_id { get; set; }

    public int ticket_id { get; set; }

    public int usuario_id { get; set; }

    public string comentario { get; set; } = null!;

    public DateTime fecha_creacion { get; set; }

    public virtual ticket ticket { get; set; } = null!;

    public virtual usuario usuario { get; set; } = null!;
}
