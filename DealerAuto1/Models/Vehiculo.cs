using System;
using System.Collections.Generic;

namespace DealerAuto1.Models;

public partial class Vehiculo
{
    public int IdVehiculo { get; set; }

    public string? Marca { get; set; }

    public string? Modelo { get; set; }

    public int? Año { get; set; }

    public string? Color { get; set; }

    public string? Vin { get; set; }

    public string? Tipo { get; set; }

    public decimal? Precio { get; set; }

    public string? Condicion { get; set; }

    public int? IdProveedor { get; set; }

    public bool? Estado { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual Proveedore? IdProveedorNavigation { get; set; }

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();

    public virtual ICollection<Seguro> Seguros { get; set; } = new List<Seguro>();

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
