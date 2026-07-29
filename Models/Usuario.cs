using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(80)]
        public string Nombre { get; set; } = string.Empty;
        [Required, StringLength(80)]
        public string Apellido { get; set; } = string.Empty;
        [Required, StringLength(40)]
        public string Username { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(120)]
        public string Correo { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required]
        public string Rol { get; set; } = "Estudiante";
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
    }
}
