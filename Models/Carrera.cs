using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.Models
{
    public class Carrera
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(80)]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string Descripcion { get; set; } = string.Empty;
        [Required]
        public string PerfilProfesional { get; set; } = string.Empty;
        [Required]
        public string CampoLaboral { get; set; } = string.Empty;
        [Required, StringLength(40)]
        public string Duracion { get; set; } = "3 años";
        [Required, StringLength(120)]
        public string TituloOtorgado { get; set; } = string.Empty;
        [Required]
        public string AreaFormacion { get; set; } = string.Empty;
        public int CargaHoraria { get; set; } = 3600;
        [StringLength(300)]
        public string? ImagenUrl { get; set; }
        public ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
        public ICollection<Materia> Materias { get; set; } = new List<Materia>();
    }
}
