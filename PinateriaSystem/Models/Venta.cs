using System.ComponentModel.DataAnnotations;

namespace PinateriaSystem.Models
{
    public class Venta
    {
        [Key]
        public int VentaID { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio")]
        [Display(Name = "Cliente")]
        public int ClienteID { get; set; }

        [Display(Name = "Fecha de Venta")]
        public DateTime FechaVenta { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El subtotal es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El subtotal debe ser mayor a 0")]
        [Display(Name = "Subtotal (S/)")]
        public decimal Subtotal { get; set; }

        [Required(ErrorMessage = "El IGV es obligatorio")]
        [Range(0, double.MaxValue, ErrorMessage = "El IGV no puede ser negativo")]
        [Display(Name = "IGV (S/)")]
        public decimal IGV { get; set; }

        [Required(ErrorMessage = "El total es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor a 0")]
        [Display(Name = "Total (S/)")]
        public decimal Total { get; set; }

        // Propiedad de navegación opcional
        public Cliente? Cliente { get; set; }

        // Colección inicializada para evitar null
        public ICollection<DetalleVenta> DetalleVentas { get; set; } = new List<DetalleVenta>();
    }
}
