using System.ComponentModel.DataAnnotations;

public class FunkoViewModel
{
    public long Id { get; set; }

    [Required(ErrorMessage = "funkonombreobligatorioerror")]
    [StringLength(60, ErrorMessage = "nombrelargoerror")]
    [MinLength(2, ErrorMessage = "nombreminimoerror")]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "funkofranquiciabligatoriaerror")]
    [StringLength(150, ErrorMessage = "franquicialargoerror")]
    [MinLength(2, ErrorMessage = "franquiciaminimoerror")]
    [Display(Name = "Franquicia")]
    public string Franchise { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "funkomumeroeror")]
    [Display(Name = "Número")]
    public int Number { get; set; }

    [Required]
    [Range(0.01, 100000, ErrorMessage = "funkopreciorangoerror")]
    [Display(Name = "Precio (€)")]
    public double Price { get; set; }

    [Required(ErrorMessage = "funkocategoriaseleccionerror")]
    [Display(Name = "Categoría")]
    public string CategoryId { get; set; } = string.Empty;

    [Required(ErrorMessage = "funkoproveedorseleccionerror")]
    [Display(Name = "Proveedor")]
    public string SupplierId { get; set; } = string.Empty;

    public CategoryDto? Category { get; set; }
    public SupplierDto? Supplier { get; set; }

    public IReadOnlyList<CategoryDto> Categories { get; set; } = [];
    public IReadOnlyList<SupplierDto> Suppliers { get; set; } = [];

    [Display(Name = "Imagen actual")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Nueva imagen")]
    public IFormFile? ImageFile { get; set; }

    public uint RowVersion { get; set; }
}