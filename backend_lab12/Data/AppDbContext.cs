using backend_lab12.Models;
using Microsoft.EntityFrameworkCore;

namespace backend_lab12.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
            // уникальный индекс на название продукта (для демонстрации ошибки)
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Name)
            .IsUnique();

        // нач. данные
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Ноутбук", Price = 45000, Stock = 10 },
            new Product { Id = 2, Name = "Мышь", Price = 1200, Stock = 50 }
        );
    }
}