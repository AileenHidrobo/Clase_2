using System.ComponentModel.DataAnnotations;

namespace Clase_2.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, MinimumLength = 5)]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(10, MinimumLength = 10)]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(50, MinimumLength = 5)]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        [StringLength(40)]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La ciudad es obligatoria")]
        [StringLength(30, MinimumLength = 3)]
        public string Ciudad { get; set; }
    }
}