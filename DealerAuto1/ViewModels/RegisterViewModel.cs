using System.ComponentModel.DataAnnotations;

namespace DealerAuto1.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Se requiere correo electronico")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Se requiere contraseña")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "El {0} debe tener entre {2} y {1} caracteres como máximo.")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword", ErrorMessage = "La contraseña no coincide")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Se requiere confirmar contraseña.")]
        [DataType(DataType.Password)]
        [Display(Name = "confirmar Contraseña")]
        public string ConfirmPassword { get; set; }
    }
}
