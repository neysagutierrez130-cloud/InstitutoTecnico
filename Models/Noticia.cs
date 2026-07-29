using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.Models
{
    public class Noticia
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(180)]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        public string Contenido { get; set; } = string.Empty;
        [Required, StringLength(40)]
        public string Categoria { get; set; } = "Aviso";
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        [StringLength(300)]
        public string? Imagen { get; set; }
    }
}
