using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.Models
{
    public class Estudiante
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(20)]
        public string CI { get; set; } = string.Empty;
        [Required, StringLength(80)]
        public string Nombres { get; set; } = string.Empty;
        [Required, StringLength(80)]
        public string Apellidos { get; set; } = string.Empty;
        [Required]
        public DateTime FechaNacimiento { get; set; }
        [Required, StringLength(20)]
        public string Sexo { get; set; } = string.Empty;
        [Required, StringLength(200)]
        public string Direccion { get; set; } = string.Empty;
        [Required, StringLength(20)]
        public string Telefono { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public int CarreraId { get; set; }
        public Carrera? Carrera { get; set; }
        public bool InscripcionAprobada { get; set; } = false;
        public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;
    }
}
