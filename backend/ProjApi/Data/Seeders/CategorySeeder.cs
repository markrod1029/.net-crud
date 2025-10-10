using Microsoft.EntityFrameworkCore;
using ProjApi.Categories.Models;

namespace ProjApi.Data.Seeders
{
    public class CategorySeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", Description = "Electronic devices" },
                new Category { Id = 2, Name = "Kitchen", Description = "Kitchen tools" },
                new Category { Id = 3, Name = "Furniture", Description = "Home furniture" },
                new Category { Id = 4, Name = "Stationery", Description = "Office supplies" }
            );
        }
    }
}