
using FluentValidation;

public class FunkoValidator : AbstractValidator<FunkoViewModel>
{
    public FunkoValidator()
    {
        // Nombre
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres")
            .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres");

        // Franquicia
        RuleFor(x => x.Franchise)
            .NotEmpty().WithMessage("La franquicia es obligatoria")
            .MinimumLength(2).WithMessage("La franquicia debe tener al menos 2 caracteres")
            .MaximumLength(100).WithMessage("La franquicia no puede superar los 100 caracteres");

        // Número
        RuleFor(x => x.Number)
            .GreaterThan(0).WithMessage("El número debe ser mayor que cero");

        // Precio
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor que cero")
            .LessThanOrEqualTo(100000).WithMessage("El precio no puede superar los 100.000 €")
            .Must(price => !double.IsNaN(price) && !double.IsInfinity(price))
            .WithMessage("El precio introducido no es válido");

        // Categoría
        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Debes seleccionar una categoría");

        // Proveedor
        RuleFor(x => x.SupplierId)
            .NotEmpty().WithMessage("Debes seleccionar un proveedor");

        // Imagen URL
        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("La URL de la imagen no puede superar los 500 caracteres")
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));

        // Imagen subida
        RuleFor(x => x.ImageFile)
            .Must(file => file == null || file.Length <= 5 * 1024 * 1024)
            .WithMessage("La imagen no puede superar los 5 MB")
            .Must(file => file == null ||
                new[] { ".jpg", ".jpeg", ".png", ".webp" }
                    .Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
            .WithMessage("Solo se permiten imágenes JPG, JPEG, PNG o WEBP");
    }
}
