using System.ComponentModel.DataAnnotations;

namespace DealerAuto1.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Se requiere correo electronico")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Se requiere contraseña")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "¿Acuerdate de mi?")]
        public bool RememberMe { get; set; }
    }
}
