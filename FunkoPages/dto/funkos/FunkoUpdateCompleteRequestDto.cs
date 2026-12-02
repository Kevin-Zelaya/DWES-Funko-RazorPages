using System.ComponentModel.DataAnnotations;

public record FunkoUpdateCompleteRequestDto(
    [param: Required(ErrorMessage = "Nombre requerido")]
    [param: MinLength(2)]
    [param: MaxLength(100)]
    string Name,

    [param: Required(ErrorMessage = "Franquicia requerida")]
    [param: MinLength(1)]
    [param: MaxLength(100)]
    string Franchise,

    [param: Range(1, int.MaxValue)]
    int Number,

    double Price,

    [param: Required(ErrorMessage = "Categoría requerida")]
    [param: YoutubeId]
    string CategoryId,

    [param: Required(ErrorMessage = "Proveedor requerido")]
    [param: ObjectId]
    string SupplierId,

    [param: Required(ErrorMessage = "RowVersion requerido")]
    uint RowVersion
);