using System.ComponentModel.DataAnnotations;

namespace Cosas.Models
{
    public class Categoria
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
        public string nombre { get; set; } = string.Empty;
    }
}
