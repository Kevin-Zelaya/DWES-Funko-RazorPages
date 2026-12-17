using System.ComponentModel.DataAnnotations;

public class CategoryViewModel
{
    public string Id { get; set; } = string.Empty;

    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Imagen")]
    public string? ImageUrl { get; set; }

    public bool IsDelete { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeleteAt { get; set; }

    // Control de concurrencia
    public uint RowVersion { get; set; }
}