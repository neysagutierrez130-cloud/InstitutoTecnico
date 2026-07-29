using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.Models
{
    public class Contacto
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(80)]
        public string Nombre { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Correo { get; set; } = string.Empty;
        [Required, StringLength(150)]
        public string Asunto { get; set; } = string.Empty;
        [Required]
        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public bool Leido { get; set; }
    }
}
