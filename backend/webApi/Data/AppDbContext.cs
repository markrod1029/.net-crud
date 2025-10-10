using Microsoft.EntityFrameworkCore;
using webApi.Models;

namespace webApi.Data
{
    public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

            public DbSet<User> Users { get; set; }
            public DbSet<Product> Products { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<User>().HasData(
                    new User { Id = 1, Name = "Admin", Email = "admin@example.com" }
                );
                modelBuilder.Entity<Product>().HasData(
                    new Product { Id = 1, name = "Laptop", category = "Electronics", price = 45000, stock = 15, sales = 120 },
            new Product { Id = 2, name = "Mouse", category = "Electronics", price = 500, stock = 50, sales = 200 },
            new Product { Id = 3, name = "Keyboard", category = "Electronics", price = 1200, stock = 30, sales = 150 },
            new Product { Id = 4, name = "Monitor", category = "Electronics", price = 8000, stock = 20, sales = 80 },
            new Product { Id = 5, name = "Desk Chair", category = "Furniture", price = 3500, stock = 25, sales = 60 }
                );
            }
        }
    }

