using Microsoft.EntityFrameworkCore;
using ProjApi.Products.Models;

namespace ProjApi.Data.Seeders
{
    public class ProductSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 999.99m, Stock = 10, Sales = 5 },
                new Product { Id = 2, Name = "Wireless Mouse", Category = "Electronics", Price = 29.99m, Stock = 50, Sales = 30 },
                new Product { Id = 3, Name = "Coffee Mug", Category = "Kitchen", Price = 12.50m, Stock = 100, Sales = 25 },
                new Product { Id = 4, Name = "Desk Chair", Category = "Furniture", Price = 149.99m, Stock = 15, Sales = 8 },
                new Product { Id = 5, Name = "Notebook", Category = "Stationery", Price = 5.99m, Stock = 200, Sales = 150 }
            );

        }

      
    }
}