using System.ComponentModel.DataAnnotations;

namespace ProgrammingWorkshop.Models
{
    public class DatoFormulario
    {
        [Required(ErrorMessage = "Ingrese su nombre completo.")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Ingresa un email válido.")]
        [EmailAddress]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Ingrese su edad.")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Seleccione un nivel de programación.")]
        public string? Level { get; set; }
    }
}
