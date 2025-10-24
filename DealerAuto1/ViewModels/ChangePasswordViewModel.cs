using System.ComponentModel.DataAnnotations;

namespace DealerAuto1.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Se requiere correo electronico")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Se requiere contraseña")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "El {0} debe tener entre {2} y {1} caracteres como maximo")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva Contraseña")]
        [Compare("ConfirmNewPassword", ErrorMessage = "La contraseña no coincide")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Se requiere confirmar contraseña")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar nueva contraseña")]
        public string ConfirmNewPassword { get; set; }

    }
}
