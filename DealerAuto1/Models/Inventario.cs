using System;
using System.Collections.Generic;

namespace DealerAuto1.Models;

public partial class Inventario
{
    public int IdInventario { get; set; }

    public int? IdVehiculo { get; set; }

    public DateOnly? FechaIngreso { get; set; }

    public int? CantidadDisponible { get; set; }

    public string? UbicacionLote { get; set; }

    public bool? Estado { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual Vehiculo? IdVehiculoNavigation { get; set; }
}
