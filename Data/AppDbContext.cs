using Microsoft.EntityFrameworkCore;
using CqrsApp.Models;

namespace CqrsApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop",  Price = 1200.00m, Stock = 10 },
            new Product { Id = 2, Name = "Phone",   Price = 800.00m,  Stock = 25 },
            new Product { Id = 3, Name = "Headset", Price = 150.00m,  Stock = 50 }
        );
    }
}
