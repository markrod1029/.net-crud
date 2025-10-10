using Microsoft.EntityFrameworkCore;

namespace ProjApi.Data.Seeders
{
    public class DatabaseSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            CategorySeeder.Seed(modelBuilder);
            ProductSeeder.Seed(modelBuilder);
        }
    }
}