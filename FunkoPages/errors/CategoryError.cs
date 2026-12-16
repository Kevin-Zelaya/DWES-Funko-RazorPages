public static class CategoryError
{
    public static NotFoundError NotFound(long id) => NotFoundError.FromResource("Category", id.ToString());
    public static ConflictError HasFUnkos() => ConflictError.HaveRelationships("Category", "Funkos");
}