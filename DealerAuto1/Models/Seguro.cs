using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DealerAuto1.Models;

public partial class Seguro
{
    public int IdSeguro { get; set; }

    [Required(ErrorMessage = "El vehículo es obligatorio")]
    public int? IdVehiculo { get; set; }

    public string? Aseguradora { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public decimal? Costo { get; set; }

    [Required(ErrorMessage = "El Estado es obligatorio")]
    public bool? Estado { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual Vehiculo? IdVehiculoNavigation { get; set; }
}
