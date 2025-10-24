using System;
using System.Collections.Generic;

namespace DealerAuto1.Models;

public partial class Pago
{
    public int IdPago { get; set; }

    public int? IdVenta { get; set; }

    public DateOnly? FechaPago { get; set; }

    public decimal? Monto { get; set; }

    public string? MetodoPago { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual Venta? IdVentaNavigation { get; set; }
}
