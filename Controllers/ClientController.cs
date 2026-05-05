using lab08_ricardoquispe.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lab08_ricardoquispe.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ClientController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Ejercicio 1: Obtener clientes por nombre
    [HttpGet("by-name/{name}")]
    public async Task<IActionResult> GetByName(string name)
    {
        var clients = await _unitOfWork.Clients.GetByNameAsync(name);
        return Ok(clients);
    }
}