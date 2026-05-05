using lab08_ricardoquispe.Models;
using lab08_ricardoquispe.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace lab08_ricardoquispe.Repositories.Implements;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    // Ejercicio 6
    public async Task<IEnumerable<Order>> GetOrdersAfterDateAsync(DateTime date)
    {
        var utcDate = DateTime.SpecifyKind(date, DateTimeKind.Utc);
        return await _context.Orders
            .Where(o => o.OrderDate > utcDate)
            .ToListAsync();
    }

    // Ejercicio 9
    public async Task<object?> GetClientWithMostOrdersAsync()
    {
        return await _context.Orders
            .GroupBy(o => o.ClientId)
            .Select(g => new
            {
                ClientId = g.Key,
                TotalOrders = g.Count()
            })
            .OrderByDescending(g => g.TotalOrders)
            .FirstOrDefaultAsync();
    }

    // Ejercicio 11
    public async Task<IEnumerable<object>> GetProductsByClientAsync(int clientId)
    {
        return await _context.Orders
            .Where(o => o.ClientId == clientId)
            .SelectMany(o => o.OrderDetails)
            .Select(od => new
            {
                ProductName = od.Product.Name
            })
            .ToListAsync();
    }
}