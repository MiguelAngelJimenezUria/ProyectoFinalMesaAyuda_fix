using System;
using System.Collections.Generic;

namespace ProyectoFinalMesaAyuda.Infrastructure;

public partial class usuario
{
    public int usuario_id { get; set; }

    public string nombre { get; set; } = null!;

    public string apellido { get; set; } = null!;

    public string correo { get; set; } = null!;

    public string password_hash { get; set; } = null!;

    public string rol { get; set; } = null!;

    public bool activo { get; set; }

    public DateTime fecha_creacion { get; set; }

    public virtual ICollection<seguimiento> seguimientos { get; set; } = new List<seguimiento>();

    public virtual ICollection<ticket> ticketclientes { get; set; } = new List<ticket>();

    public virtual ICollection<ticket> tickettecnicos { get; set; } = new List<ticket>();
}
