using FluentValidation;

public class LoginInputValidator : AbstractValidator<LoginInput>
{
    public LoginInputValidator()
    {
        // Correo electrónico
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("authemailobligatorioerror")
            .EmailAddress()
            .WithMessage("authemailerror");

        // Contraseña
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("authcontrasenaerror");
    }
}

public class RegistroInputValidator : AbstractValidator<RegistroInput>
{
    public RegistroInputValidator()
    {
        // Correo electrónico
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("authemailobligatorioerror")
            .EmailAddress()
            .WithMessage("authemailerror");

        // Contraseña
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("authcontrasenaerror");

        // Confirmar contraseña
        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .WithMessage("registrocontrasenaconfirmarerror")
            .Equal(x => x.Password)
            .WithMessage("registrocontrasenacoincideerror");
    }
}
