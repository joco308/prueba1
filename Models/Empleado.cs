using System;
using System.Collections.Generic;

namespace prueba1.Models;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdDepartamento { get; set; }

    public decimal Salario { get; set; }

    public DateOnly FechaIngreso { get; set; }

    public DateOnly? FechaBaja { get; set; }

    public virtual ICollection<Asignacione> Asignaciones { get; set; } = new List<Asignacione>();

    public virtual Departamento IdDepartamentoNavigation { get; set; } = null!;
}
