using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.ViewModels
{
    public class RegistroVM
    {
        [Required, StringLength(20)] public string CI { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Nombres { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Apellidos { get; set; } = string.Empty;
        [Required] public DateTime FechaNacimiento { get; set; }
        [Required] public string Sexo { get; set; } = string.Empty;
        [Required] public string Direccion { get; set; } = string.Empty;
        [Required] public string Telefono { get; set; } = string.Empty;
        [Required, EmailAddress] public string Correo { get; set; } = string.Empty;
        [Required] public int CarreraId { get; set; }
        [Required] public string Username { get; set; } = string.Empty;
        [Required, DataType(DataType.Password), MinLength(6)] public string Password { get; set; } = string.Empty;
    }
}
