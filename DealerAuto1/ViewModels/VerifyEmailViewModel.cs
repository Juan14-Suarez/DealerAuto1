using System.ComponentModel.DataAnnotations;

namespace DealerAuto1.ViewModels
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "Se requiere correo electronico")]
        [EmailAddress]
        public string Email { get; set; }

    }
}
