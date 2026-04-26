using System.ComponentModel.DataAnnotations;

namespace Peluqueria.Models
{
    public class Servicio
    {
        public int Id { get; set; }
        [Display(Name = "Tipo de servicio.")]
        [Required(ErrorMessage = "El campo servicio es obligatorio.")]
        public string TipoServicio { get; set; } = string.Empty;
    }
}
