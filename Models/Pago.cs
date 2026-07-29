using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.Models
{
    public class Pago
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(20)]
        public string Codigo { get; set; } = string.Empty;
        public int EstudianteId { get; set; }
        public Estudiante? Estudiante { get; set; }
        [Required, StringLength(120)]
        public string Concepto { get; set; } = string.Empty;
        [Required]
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        [Required, StringLength(20)]
        public string Estado { get; set; } = "Pendiente";
        [StringLength(300)]
        public string? Comprobante { get; set; }
    }
}
