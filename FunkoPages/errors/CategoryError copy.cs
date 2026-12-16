public static class SupplierError
{
    public static NotFoundError NotFound(long id) => NotFoundError.FromResource("Category", id.ToString());
    public static ConflictError HasFUnkos() => ConflictError.HaveRelationships("Supplier", "Funkos");
}