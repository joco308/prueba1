using System;
using System.Collections.Generic;

namespace prueba1.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Usuario1 { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public bool Activo { get; set; }
}
