using System;
using System.Collections.Generic;

namespace prueba1.Models;

public partial class Cliente
{

    public Cliente() { }

    public Cliente(string Nombre, string Apellido, string Ciudad)
    {
      this.Nombre=Nombre;
      this.Apellido=Apellido;
      this.Ciudad=Ciudad;  
    }

    public int IdCliente { get; set; }

    public string Nombre { get; set; }

    public string Apellido { get; set; }

    public string Ciudad { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual ICollection<VentasAnuale> VentasAnuales { get; set; } = new List<VentasAnuale>();

    
}
