using System.ComponentModel.DataAnnotations;

namespace PinateriaSystem.Models
{
    public class Categoria
    {
        [Key]
        public int CategoriaID { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        public string NombreCategoria { get; set; }

        public string Descripcion { get; set; }

        // Relación: Una categoría puede tener muchos productos
        public ICollection<Producto> Productos { get; set; }
    }
}