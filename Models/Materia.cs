using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.Models
{
    public class Materia
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(20)]
        public string Codigo { get; set; } = string.Empty;
        [Required, StringLength(180)]
        public string Nombre { get; set; } = string.Empty;
        public int Horas { get; set; }
        public int Anio { get; set; }
        [StringLength(20)]
        public string? PrerequisitoCodigo { get; set; }
        public int CarreraId { get; set; }
        public Carrera? Carrera { get; set; }
    }
}
