using System.ComponentModel.DataAnnotations;

public class FunkoViewModel
{
    public long Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La franquicia es obligatoria")]
    [Display(Name = "Franquicia")]
    public string Franchise { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    [Display(Name = "Número")]
    public int Number { get; set; }

    [Required]
    [Range(0.01, 100000)]
    [Display(Name = "Precio (€)")]
    public double Price { get; set; }

    [Required(ErrorMessage = "Selecciona una categoría")]
    [Display(Name = "Categoría")]
    public string CategoryId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona un proveedor")]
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