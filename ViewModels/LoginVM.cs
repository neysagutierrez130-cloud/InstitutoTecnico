using System.ComponentModel.DataAnnotations;

namespace InstitutoTecnico.ViewModels
{
    public class LoginVM
    {
        [Required, Display(Name = "Usuario o Correo")]
        public string UsernameOrEmail { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
