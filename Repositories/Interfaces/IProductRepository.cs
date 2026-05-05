using lab08_ricardoquispe.Models;

namespace lab08_ricardoquispe.Repositories.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByPriceGreaterThanAsync(decimal price);
    Task<Product?> GetMostExpensiveAsync();
    Task<decimal> GetAveragePriceAsync();
    Task<IEnumerable<Product>> GetProductsWithoutDescriptionAsync();
}