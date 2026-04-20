using System;
using System.Collections.Generic;

namespace prueba1.Models;

public partial class VentasAnuale
{
    public int IdVentaAnual { get; set; }

    public int IdCliente { get; set; }

    public int Anio { get; set; }

    public decimal TotalVentas { get; set; }

    public DateTime? FechaCalculo { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
