using System;
using System.Collections.Generic;

namespace prueba1.Models;

public partial class Asignacione
{
    public int IdAsignacion { get; set; }

    public int IdEmpleado { get; set; }

    public int IdProyecto { get; set; }

    public int HorasAsignadas { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual Proyecto IdProyectoNavigation { get; set; } = null!;
}
