using lab08_ricardoquispe.Models;

namespace lab08_ricardoquispe.Repositories.Interfaces;

public interface IOrderDetailRepository : IRepository<OrderDetail>
{
    Task<IEnumerable<object>> GetProductsByOrderAsync(int orderId);
    Task<int> GetTotalQuantityByOrderAsync(int orderId);
    Task<IEnumerable<object>> GetAllOrdersWithDetailsAsync();
    Task<IEnumerable<object>> GetClientsByProductAsync(int productId);
}