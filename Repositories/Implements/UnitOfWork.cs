using lab08_ricardoquispe.Models;
using lab08_ricardoquispe.Repositories.Interfaces;

namespace lab08_ricardoquispe.Repositories.Implements;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public IClientRepository Clients { get; }
    public IProductRepository Products { get; }
    public IOrderRepository Orders { get; }
    public IOrderDetailRepository OrderDetails { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Clients = new ClientRepository(context);
        Products = new ProductRepository(context);
        Orders = new OrderRepository(context);
        OrderDetails = new OrderDetailRepository(context);
    }

    public async Task<int> SaveAsync() => await _context.SaveChangesAsync();
    public void Dispose() => _context.Dispose();
}