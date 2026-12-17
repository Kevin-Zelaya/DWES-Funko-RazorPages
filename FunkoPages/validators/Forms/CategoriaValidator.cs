using FluentValidation;
using Microsoft.Extensions.Localization;

public class CategoryValidator : AbstractValidator<CategoryViewModel>
{
    public CategoryValidator(IStringLocalizer<SharedResources> localizer)
    {
        // Nombre
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(localizer["categorianombreobligatorioerror"])

            .MinimumLength(2)
            .WithMessage(localizer["categorianombreminimoerror"])

            .MaximumLength(60)
            .WithMessage(localizer["categorianombrelargoerror"]);

        // Descripción
        RuleFor(x => x.Description)
            .MaximumLength(250)
            .WithMessage(localizer["categoriadescripcionlargoerror"]);

        // Imagen URL
        RuleFor(x => x.ImageUrl)
            .MaximumLength(500)
            .WithMessage(localizer["categoriaimagenlargoerror"])
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));

        RuleFor(x => x.ImageUrl)
            .Must(BeAValidUrl)
            .WithMessage(localizer["categoriaimagenurlerror"])
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
    }

    private static bool BeAValidUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp ||
                uri.Scheme == Uri.UriSchemeHttps);
    }
}