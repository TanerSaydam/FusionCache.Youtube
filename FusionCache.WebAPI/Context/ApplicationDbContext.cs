using Bogus;
using Microsoft.EntityFrameworkCore;

namespace FusionCache.WebAPI.Context;

public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }
    public DbSet<Product> Products { get; set; }
}

public sealed class Product
{
    public Product()
    {
        Id = Guid.CreateVersion7();
    }
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }

    public static List<Product> SeedData()
    {
        var res = new List<Product>();
        for (int i = 0; i < 100; i++)
        {
            Faker faker = new();
            Product product = new()
            {
                Name = faker.Commerce.ProductName(),
                Price = faker.Commerce.Random.Decimal(10, 10000)
            };
            res.Add(product);
        }

        return res;
    }
}