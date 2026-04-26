using System.ComponentModel.DataAnnotations;

namespace Peluqueria.Models
{
    public class Turno
    {
        public int Id { get; set; }

        [Display(Name = "Nombre del cliente.")]
        [Required(ErrorMessage = "El campo nombre es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;

        public int ServicioId { get; set; }
        public Servicio? Servicio { get; set; }
        public DateTime HoraTurno { get; set; }
        [Display(Name = "Precio del turno.")]
        [Range(0, int.MaxValue, ErrorMessage = "El valor del turno debe ser positivo.")]
        [Required(ErrorMessage = "El campo precio es obligatorio.")]
        public int Precio { get; set; }
    }
}
