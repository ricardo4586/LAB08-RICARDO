using lab08_ricardoquispe.Models;

namespace lab08_ricardoquispe.Repositories.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetOrdersAfterDateAsync(DateTime date);
    Task<object?> GetClientWithMostOrdersAsync();
    Task<IEnumerable<object>> GetProductsByClientAsync(int clientId);
}