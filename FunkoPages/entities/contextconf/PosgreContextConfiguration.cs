using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using Serilog;

public abstract class PosgreContextConfiguration
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        Log.Debug("[DBCONTEXT-CONFIG] Configurando entidades para el proveedor 'PosgreSql'");
        modelBuilder.Entity<Funko>(entity =>
        {
            ///<summary> Generar id </summary>
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id).ValueGeneratedOnAdd();

            ///<summary> Nombre como indice </summary>
            entity.HasIndex(p => p.Name)
            .IsUnique();
            entity.Property(p => p.Name)
            .HasMaxLength(100);

            ///<summary> Franquicia </summary>
            entity.Property(p => p.Franchise).HasMaxLength(100);
            ///<summary> número </summary>
            entity.Property(p => p.Number).IsRequired();
            ///<summary> Exclusivo valor por defecto false </summary>
            entity.Property(p => p.Exclusive).HasDefaultValue(false);
            ///<summary> Precio requerido </summary>
            entity.Property(p => p.Price).IsRequired(true);
            ///<summary> Eliminado, valor por defecto false </summary>
            entity.Property(p => p.IsDelete).HasDefaultValue(false);
            ///<summary> Fecha de creado </summary>
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            ///<summary> Fecha de actualizado </summary>
            entity.Property(p => p.UpdatedAt).IsRequired(false).HasDefaultValue(null);
            ///<summary> Fecha de eliminado </summary>
            entity.Property(p => p.DeleteAT).IsRequired(false).HasDefaultValue(null);
            ///<summary> Versión de la fila para control de concurrencia </summary>
            entity.Property(s => s.RowVersion).IsRowVersion();

            //<summary> Relación con categoria </summary>
            entity.HasOne(f => f.Category)
                .WithMany(c => c.Funkos)
                .HasForeignKey(f => f.CategoryId);

            entity.HasQueryFilter(f => !f.IsDelete);

            entity.HasData(
                new Funko
                {
                    Id = 1,
                    Name = "Batman",
                    Franchise = "DC Comics",
                    Number = 1,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "aB3_xY7-kL9",
                    Exclusive = false,
                    Price = 14.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Funko
                {
                    Id = 2,
                    Name = "Spider-Man",
                    Franchise = "Marvel",
                    Number = 3,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "aB3_xY7-kL9",
                    Exclusive = false,
                    Price = 16.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Funko
                {
                    Id = 3,
                    Name = "Iron Man",
                    Franchise = "Marvel",
                    Number = 4,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "aB3_xY7-kL9",
                    Exclusive = true,
                    Price = 19.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Funko
                {
                    Id = 4,
                    Name = "Naruto Uzumaki",
                    Franchise = "Naruto",
                    Number = 71,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "aB3_xY7-kL9",
                    Exclusive = false,
                    Price = 15.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Funko
                {
                    Id = 5,
                    Name = "Goku",
                    Franchise = "Dragon Ball Z",
                    Number = 10,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "aB3_xY7-kL9",
                    Exclusive = true,
                    Price = 21.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Funko
                {
                    Id = 6,
                    Name = "Mickey Mouse",
                    Franchise = "Disney",
                    Number = 1,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "aB3_xY7-kL9",
                    Exclusive = false,
                    Price = 12.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Funko
                {
                    Id = 7,
                    Name = "Darth Vader",
                    Franchise = "Star Wars",
                    Number = 1,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "M4rV3l_82-X",
                    Exclusive = false,
                    Price = 18.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Funko
                {
                    Id = 8,
                    Name = "Link",
                    Franchise = "The Legend of Zelda",
                    Number = 89,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "M4rV3l_82-X",
                    Exclusive = false,
                    Price = 17.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Funko
                {
                    Id = 9,
                    Name = "Harry Potter",
                    Franchise = "Harry Potter",
                    Number = 1,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "D1sN3y-5QwZ",
                    Exclusive = true,
                    Price = 22.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Funko
                {
                    Id = 10,
                    Name = "Pikachu",
                    Franchise = "Pokémon",
                    Number = 353,
                    SupplierId = "6aee3ce4035ea0d4b4a44432",
                    CategoryId = "D1sN3y-5QwZ",
                    Exclusive = false,
                    Price = 13.99,
                    Imagen = "/uploads/funkos/default.png",
                    IsDelete = false,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
    });
        
        modelBuilder.Entity<Category>(entity =>
        {
            ///<summary> UUID como id </summary>
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .HasValueGenerator<YoutubeIdValueGenerator>()
                .ValueGeneratedOnAdd();
            ///<summary> Nombre requerido </summary>
            entity.Property(e => e.Name).IsRequired();
            ///<summary> Control de concurrencia </summary>
            entity.Property(c => c.RowVersion).IsRowVersion();
            entity.Property(c =>c.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            ///<summary> Fecha de actualización valor por defecto "ahora" </summary>
            entity.Property(c =>c.UpdatedAt).IsRequired(false).HasDefaultValue(null);
            ///<summary> Fecha de eliminado </summary>
            entity.Property(c => c.DeleteAT).IsRequired(false).HasDefaultValue(null);
            ///<summary> Versión de la fila para control de concurrencia </summary>
            entity.Property(s => s.RowVersion).IsRowVersion();


            entity.HasData(
                new Category
                {
                    Id = "aB3_xY7-kL9",
                    Name = "Anime",
                    Description = "Figuras Funko de series y películas de anime."
                },
                new Category
                {
                    Id = "M4rV3l_82-X",
                    Name = "Marvel",
                    Description = "Figuras Funko de superhéroes y personajes de Marvel."
                },
                new Category
                {
                    Id = "D1sN3y-5QwZ", // para crear desde consulta más rapido
                    Name = "DC Comics",
                    Description = "Figuras Funko de héroes y villanos de DC Comics."
                },
                new Category
                {
                    Id = YoutubeIdValueGenerator.GenerateId(),
                    Name = "Disney",
                    Description = "Figuras Funko de personajes clásicos y modernos de Disney."
                },
                new Category
                {
                    Id = YoutubeIdValueGenerator.GenerateId(),
                    Name = "Videojuegos",
                    Description = "Figuras Funko de personajes del mundo de los videojuegos."
                },
                new Category
                {
                    Id = YoutubeIdValueGenerator.GenerateId(),
                    Name = "Películas y series",
                    Description = "Figuras Funko de películas y series de televisión."
                }
            );
        });
    }
    
}