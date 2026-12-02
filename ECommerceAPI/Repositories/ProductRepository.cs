
using ECommerceAPI.Data;
using ECommerceAPI.Models;
using ECommerceAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get Product By ID
        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        // Get All Products with Pagination
        public async Task<List<Product>> GetProductsAsync(
            int skip,
            int take,
            int? categoryId = null)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            // Filter products by category
            if (categoryId.HasValue)
            {
                query = query.Where(
                    p => p.CategoryId == categoryId.Value);
            }

            return await query
                .OrderBy(p => p.ProductId)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        // Get Total Products Count
        public async Task<int> GetTotalProductsCountAsync(
            int? categoryId = null)
        {
            var query = _context.Products.AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(
                    p => p.CategoryId == categoryId.Value);
            }

            return await query.CountAsync();
        }

        // Add Product
        public async Task<Product> AddProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return await _context.Products
                .Include(p => p.Category)
                .FirstAsync(p => p.ProductId == product.ProductId);
        }

        // Update Product
        public async Task<Product?> UpdateProductAsync(Product product)
        {
            var existingProduct = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(
                    p => p.ProductId == product.ProductId);

            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.ProductName = product.ProductName;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.StockQuantity = product.StockQuantity;
            existingProduct.ImageUrl = product.ImageUrl;
            existingProduct.Brand = product.Brand;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.IsActive = product.IsActive;
            existingProduct.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return existingProduct;
        }

        // Delete Product
        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(
                    p => p.ProductId == productId);

            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return true;
        }

        // Check Product Exists
        public async Task<bool> ProductExistsAsync(int productId)
        {
            return await _context.Products
                .AnyAsync(p => p.ProductId == productId);
        }
    }
}
