using System.ComponentModel.DataAnnotations;

namespace CrudContctosMVC.Models
{
    public class Contacto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo no es válido")]
        public string Correo { get; set; }

        [Phone(ErrorMessage = "El teléfono no es válido")]
        [StringLength(10)]
        public string? Telefono { get; set; }

        [StringLength(20)]
        public string? Direccion { get; set; }


    }
}
