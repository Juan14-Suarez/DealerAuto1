using System;
using System.Collections.Generic;

namespace DealerAuto1.Models;

public partial class Venta
{
    public int IdVenta { get; set; }

    public int? IdCliente { get; set; }

    public int? UsuarioId { get; set; }

    public int? IdVehiculo { get; set; }

    public decimal? PrecioVenta { get; set; }

    public string? FormaPago { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual Cliente? IdClienteNavigation { get; set; }

    public virtual Usuario? Usuario { get; set; }

    public virtual Vehiculo? IdVehiculoNavigation { get; set; }

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
