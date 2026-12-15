
using System.ComponentModel.DataAnnotations;

public class RegistroInput
{
    [Required(ErrorMessage = "authemailobligatorioerror")]
    [EmailAddress(ErrorMessage = "authemailerror")]
    [Display(Name = "Correo electrónico")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "authcontrasenaerror")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "registrocontrasenaconfirmarerror")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "registrocontrasenacoincideerror")]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
