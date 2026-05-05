using lab08_ricardoquispe.Models;
using lab08_ricardoquispe.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace lab08_ricardoquispe.Repositories.Implements;

public class OrderDetailRepository : Repository<OrderDetail>, IOrderDetailRepository
{
    public OrderDetailRepository(AppDbContext context) : base(context) { }

    // Ejercicio 3
    public async Task<IEnumerable<object>> GetProductsByOrderAsync(int orderId)
    {
        return await _context.OrderDetails
            .Where(od => od.OrderId == orderId)
            .Select(od => new
            {
                ProductName = od.Product.Name,
                od.Quantity
            })
            .ToListAsync();
    }

    // Ejercicio 4
    public async Task<int> GetTotalQuantityByOrderAsync(int orderId)
    {
        return await _context.OrderDetails
            .Where(od => od.OrderId == orderId)
            .Select(od => od.Quantity)
            .SumAsync();
    }

    // Ejercicio 10
    public async Task<IEnumerable<object>> GetAllOrdersWithDetailsAsync()
    {
        return await _context.OrderDetails
            .Where(od => od.OrderId != null)
            .Select(od => new
            {
                od.OrderId,
                ProductName = od.Product.Name,
                od.Quantity
            })
            .ToListAsync();
    }

    // Ejercicio 12
    public async Task<IEnumerable<object>> GetClientsByProductAsync(int productId)
    {
        return await _context.OrderDetails
            .Where(od => od.ProductId == productId)
            .Select(od => new
            {
                ClientName = od.Order.Client.Name
            })
            .ToListAsync();
    }
}