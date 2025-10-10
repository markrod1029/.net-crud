using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ProjApi.Categories.Models;
using ProjApi.Data.Configurations;
using ProjApi.Data.Seeders;
using ProjApi.Products.Models;
using System.IO;

namespace ProjApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() { }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Load .env file for design-time (migrations)
                Env.Load();

                var dbHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
                var dbPort = Environment.GetEnvironmentVariable("DB_PORT") ?? "3306";
                var dbDatabase = Environment.GetEnvironmentVariable("DB_DATABASE") ?? "projapi_db";
                var dbUsername = Environment.GetEnvironmentVariable("DB_USERNAME") ?? "root";
                var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "";

                var connectionString = $"server={dbHost};port={dbPort};database={dbDatabase};user={dbUsername};password={dbPassword};";

                optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());

            DatabaseSeeder.Seed(modelBuilder);
        }
    }
}