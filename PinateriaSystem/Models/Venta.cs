using System.ComponentModel.DataAnnotations;

namespace PinateriaSystem.Models
{
    public class Venta
    {
        [Key]
        public int VentaID { get; set; }

        [Required]
        public int ClienteID { get; set; }

        public DateTime FechaVenta { get; set; } = DateTime.Now;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El subtotal debe ser mayor a 0")]
        public decimal Subtotal { get; set; }

        [Required]
        public decimal IGV { get; set; }

        [Required]
        public decimal Total { get; set; }

        // Relaciones
        public Cliente Cliente { get; set; }
        public ICollection<DetalleVenta> DetalleVentas { get; set; }
    }
}