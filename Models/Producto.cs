using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cosas.Models
{
    public class Producto
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre del producto.")]
        [StringLength(100)]
        public string nombre { get; set; } = string.Empty;

        [StringLength(50)]
        public string? marca { get; set; }

        [Required(ErrorMessage = "Ingrese el precio.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal precio { get; set; }

        [DataType(DataType.Date)]
        public DateTime? fecha_compra { get; set; }

        [DataType(DataType.Date)]
        public DateTime? fecha_vencimiento { get; set; }

        [Required(ErrorMessage = "Ingrese la cantidad.")]
        [Range(1, 9999)]
        public int cantidad { get; set; }

        [Required(ErrorMessage = "Ingrese el estado del producto.")]
        [StringLength(20)]
        public string estado { get; set; } = string.Empty;

        // Claves foráneas
        public int usuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int categoriaId { get; set; }
        public Categoria? Categoria { get; set; }
    }
}