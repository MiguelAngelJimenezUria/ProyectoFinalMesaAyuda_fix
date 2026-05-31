using System;
using System.Collections.Generic;

namespace ProyectoFinalMesaAyuda.Infrastructure;

public partial class ticket
{
    public int ticket_id { get; set; }

    public string titulo { get; set; } = null!;

    public string descripcion { get; set; } = null!;

    public int cliente_id { get; set; }

    public int? tecnico_id { get; set; }

    public string estado { get; set; } = null!;

    public string prioridad { get; set; } = null!;

    public DateTime fecha_creacion { get; set; }

    public DateTime fecha_actualizacion { get; set; }

    public DateTime? fecha_cierre { get; set; }

    public virtual usuario cliente { get; set; } = null!;

    public virtual ICollection<seguimiento> seguimientos { get; set; } = new List<seguimiento>();

    public virtual usuario? tecnico { get; set; }
}
