using System.ComponentModel.DataAnnotations;

namespace Cosas.Models
{
    public class Usuario
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "Se requiere el nombre completo.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string nombre_completo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere una dirección de correo electrónico.")]
        [EmailAddress(ErrorMessage = "Dirección de correo electrónico no válida.")]
        [StringLength(100)]
        public string correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere una contraseña.")]
        [DataType(DataType.Password)]
        [StringLength(255, MinimumLength = 6,
            ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        public string contrasena { get; set; } = string.Empty;
    }
}