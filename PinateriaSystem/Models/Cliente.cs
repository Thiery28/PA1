using System.ComponentModel.DataAnnotations;

namespace PinateriaSystem.Models
{
    public class Cliente
    {
        [Key]
        public int ClienteID { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        [Display(Name = "Nombre del Cliente")]
        public string NombreCliente { get; set; }

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [StringLength(8, ErrorMessage = "El DNI debe tener 8 caracteres")]
        public string DNI { get; set; }

        [StringLength(150, ErrorMessage = "Máximo 150 caracteres")]
        [Display(Name = "Dirección")]
        public string? Direccion { get; set; }

        [Phone(ErrorMessage = "Formato de teléfono no válido")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string? Email { get; set; }

        // Relación: Un cliente puede tener muchas ventas (no requerida)
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}
