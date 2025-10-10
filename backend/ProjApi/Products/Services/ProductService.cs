using Microsoft.EntityFrameworkCore;
using ProjApi.Data;
using ProjApi.Products.DTOs;
using ProjApi.Products.Models;
using System.Linq.Expressions;

namespace ProjApi.Products.Services
{
    public class ProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(ApplicationDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Get all products - projected in SQL for efficiency
        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            return await _context.Products
                .Select(MapToDtoProjection)
                .ToListAsync();
        }

        // Get product by ID
        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Where(p => p.Id == id)
                .Select(MapToDtoProjection)
                .FirstOrDefaultAsync();
        }

        // Create product
        public async Task<ProductDto> CreateProductAsync(ProductDto productDto)
        {
            if (await _context.Products.AnyAsync(p => p.Name.ToLower() == productDto.Name.ToLower()))
                throw new InvalidOperationException($"Product '{productDto.Name}' already exists.");

            var product = new Product
            {
                Name = productDto.Name,
                Category = productDto.Category,
                Price = productDto.Price,
                Stock = productDto.Stock,
                Sales = productDto.Sales,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product created: {Name} (ID: {Id})", product.Name, product.Id);

            // Use SQL projection to return only needed fields
            return await _context.Products
                .Where(p => p.Id == product.Id)
                .Select(MapToDtoProjection)
                .FirstAsync();
        }

        // Update product
        public async Task<ProductDto?> UpdateProductAsync(int id, ProductDto productDto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            if (await _context.Products.AnyAsync(p => p.Id != id && p.Name.ToLower() == productDto.Name.ToLower()))
                throw new InvalidOperationException($"Another product with name '{productDto.Name}' already exists.");

            product.Name = productDto.Name;
            product.Category = productDto.Category;
            product.Price = productDto.Price;
            product.Stock = productDto.Stock;
            product.Sales = productDto.Sales;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Return as projection for efficiency
            return await _context.Products
                .Where(p => p.Id == id)
                .Select(MapToDtoProjection)
                .FirstOrDefaultAsync();
        }

        // Delete product
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product deleted: {Name} (ID: {Id})", product.Name, product.Id);
            return true;
        }

        // Get products by category
        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category)
        {
            return await _context.Products
                .Where(p => p.Category.ToLower() == category.ToLower())
                .OrderBy(p => p.Name)
                .Select(MapToDtoProjection)
                .ToListAsync();
        }

        // Get low-stock products
        public async Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(int threshold = 10)
        {
            return await _context.Products
                .Where(p => p.Stock <= threshold)
                .OrderBy(p => p.Stock)
                .Select(MapToDtoProjection)
                .ToListAsync();
        }

        // Projection for SQL queries (efficient for large datasets)
        private static readonly Expression<Func<Product, ProductDto>> MapToDtoProjection = p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Category = p.Category,
            Price = p.Price,
            Stock = p.Stock,
            Sales = p.Sales,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };

        // Helper for mapping already-loaded entities (optional)
        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Category = product.Category,
                Price = product.Price,
                Stock = product.Stock,
                Sales = product.Sales,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }
    }
}
