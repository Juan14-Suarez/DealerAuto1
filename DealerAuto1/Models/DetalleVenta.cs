using System;
using System.Collections.Generic;

namespace DealerAuto1.Models;

public partial class DetalleVenta
{
    public int IdDetalleVenta { get; set; }

    public int? IdVenta { get; set; }

    public int? IdVehiculo { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public int? Cantidad { get; set; }

    public decimal? Subtotal { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual Vehiculo? IdVehiculoNavigation { get; set; }

    public virtual Venta? IdVentaNavigation { get; set; }
}
