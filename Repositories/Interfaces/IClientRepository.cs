using lab08_ricardoquispe.Models;

namespace lab08_ricardoquispe.Repositories.Interfaces;

public interface IClientRepository : IRepository<Client>
{
    Task<IEnumerable<Client>> GetByNameAsync(string name);
}