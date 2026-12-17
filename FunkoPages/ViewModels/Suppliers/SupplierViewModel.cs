using System.ComponentModel.DataAnnotations;

public class SupplierViewModel
{
    public string Id { get; set; } = string.Empty;

    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    public string Description { get; set; } = string.Empty;

    public IReadOnlyList<FunkoDto> Funkos { get; set; } = [];

    public bool IsDeleted { get; set; }

    public DateTime CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public DateTime? DeleteAt { get; set; }

    // Control de concurrencia
    public uint RowVersion { get; set; }
}