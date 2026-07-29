using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.Models
{
    public class Configuracion
    {
        [Key]
        public int Id { get; set; } = 1;
        public string? Historia { get; set; }
        public string? Mision { get; set; }
        public string? Vision { get; set; }
        public string? Objetivos { get; set; }
        public string? Valores { get; set; }
        public string? Autoridades { get; set; }
        [StringLength(300)]
        public string? ImagenBanner { get; set; }
        [StringLength(300)]
        public string? ImagenNosotros { get; set; }
        [StringLength(200)]
        public string? Direccion { get; set; }
        [StringLength(40)]
        public string? Telefono { get; set; }
        [StringLength(120)]
        public string? Correo { get; set; }
        [StringLength(500)]
        public string? UrlMapa { get; set; }
    }
}
