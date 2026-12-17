using FluentValidation;
using Microsoft.Extensions.Localization;

public class SupplierValidator : AbstractValidator<SupplierViewModel>
{
    public SupplierValidator(IStringLocalizer<SharedResources> localizer)
    {
        // Nombre
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(localizer["proveedornombreobligatorioerror"])

            .MinimumLength(2)
            .WithMessage(localizer["proveedornombreminimoerror"])

            .MaximumLength(100)
            .WithMessage(localizer["proveedornombrelargoerror"]);

        // Descripción
        RuleFor(x => x.Description)
            .MaximumLength(250)
            .WithMessage(localizer["proveedordescripcionlargoerror"]);
    }
}