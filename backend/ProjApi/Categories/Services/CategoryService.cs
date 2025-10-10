using Microsoft.EntityFrameworkCore;
using ProjApi.Data;
using ProjApi.Categories.Models;
using ProjApi.Categories.DTOs;

namespace ProjApi.Categories.Services
{
    public class CategoryService 
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ApplicationDbContext context, ILogger<CategoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            return categories.Select(MapToDto);
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            return category == null ? null : MapToDto(category);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CategoryDto categoryDto)
        {
            // Validate category name uniqueness
            if (await _context.Categories.AnyAsync(c => c.Name.ToLower() == categoryDto.Name.ToLower()))
            {
                throw new InvalidOperationException($"Category '{categoryDto.Name}' already exists.");
            }

            var category = new Category
            {
                Name = categoryDto.Name,
                Description = categoryDto.Description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Category created: {Name} (ID: {Id})", category.Name, category.Id);
            return MapToDto(category);
        }

        public async Task<CategoryDto?> UpdateCategoryAsync(int id, CategoryDto categoryDto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return null;

            // Validate name uniqueness
            if (await _context.Categories.AnyAsync(c => c.Id != id && c.Name.ToLower() == categoryDto.Name.ToLower()))
            {
                throw new InvalidOperationException($"Another category with name '{categoryDto.Name}' already exists.");
            }

            category.Name = categoryDto.Name;
            category.Description = categoryDto.Description;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Category updated: {Name} (ID: {Id})", category.Name, category.Id);
            return MapToDto(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return false;

            // Check if category is used by any products
            var productsCount = await _context.Products.CountAsync(p => p.Category == category.Name);
            if (productsCount > 0)
            {
                throw new InvalidOperationException($"Cannot delete category '{category.Name}' because it is used by {productsCount} product(s).");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Category deleted: {Name} (ID: {Id})", category.Name, category.Id);
            return true;
        }

        private static CategoryDto MapToDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt
            };
        }
    }
}