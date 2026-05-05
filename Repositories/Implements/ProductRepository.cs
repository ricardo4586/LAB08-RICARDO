using lab08_ricardoquispe.Models;
using lab08_ricardoquispe.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace lab08_ricardoquispe.Repositories.Implements;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    // Ejercicio 2
    public async Task<IEnumerable<Product>> GetByPriceGreaterThanAsync(decimal price)
    {
        return await _context.Products
            .Where(p => p.Price > price)
            .ToListAsync();
    }

    // Ejercicio 5
    public async Task<Product?> GetMostExpensiveAsync()
    {
        return await _context.Products
            .OrderByDescending(p => p.Price)
            .FirstOrDefaultAsync();
    }

    // Ejercicio 7
    public async Task<decimal> GetAveragePriceAsync()
    {
        return await _context.Products
            .Select(p => p.Price)
            .AverageAsync();
    }

    // Ejercicio 8
    public async Task<IEnumerable<Product>> GetProductsWithoutDescriptionAsync()
    {
        return await _context.Products
            .Where(p => string.IsNullOrEmpty(p.Description))
            .ToListAsync();
    }
}