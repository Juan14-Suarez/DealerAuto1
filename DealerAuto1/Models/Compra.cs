using System;
using System.Collections.Generic;

namespace DealerAuto1.Models;

public partial class Compra
{
    public int IdCompra { get; set; }

    public DateOnly? Fecha { get; set; }

    public int? IdProveedor { get; set; }

    public int? UsuarioId { get; set; }

    public decimal? Total { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public virtual Proveedore? IdProveedorNavigation { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
