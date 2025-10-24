using DealerAuto1.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DealerAuto1.Models
{
    public class Factura
    {
        [Key]
        public int IdFactura { get; set; }

        [Required]
        [ForeignKey("Vehiculo")]
        public int IdVehiculo { get; set; }

        [Required]
        [ForeignKey("Cliente")]
        public int IdCliente { get; set; }

        [Required]
        [ForeignKey("Empleado")]
        public int IdEmpleado { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime FechaVenta { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioVenta { get; set; }

        [Required]
        [StringLength(50)]
        public string MetodoPago { get; set; }

        public string? Observaciones { get; set; }

        // Relaciones
        public virtual Vehiculo? Vehiculo { get; set; }
        public virtual Cliente? Cliente { get; set; }
        public virtual Usuario? Empleado { get; set; }
    }
}

