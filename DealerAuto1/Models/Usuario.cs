using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace DealerAuto1.Models
{
    public partial class Usuario : IdentityUser<int>
    {
        public string? NombreCompleto { get; set; }
        public string? Documento { get; set; }
        public bool? Estado { get; set; }
        public DateOnly? FechaRegistro { get; set; }

        public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();
        public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
    }
}

