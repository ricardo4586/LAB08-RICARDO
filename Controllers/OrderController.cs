using lab08_ricardoquispe.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lab08_ricardoquispe.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Ejercicio 6
    [HttpGet("after-date/{date}")]
    public async Task<IActionResult> GetOrdersAfterDate(DateTime date)
    {
        var orders = await _unitOfWork.Orders.GetOrdersAfterDateAsync(date);
        return Ok(orders);
    }

    // Ejercicio 9
    [HttpGet("client-most-orders")]
    public async Task<IActionResult> GetClientWithMostOrders()
    {
        var result = await _unitOfWork.Orders.GetClientWithMostOrdersAsync();
        return Ok(result);
    }

    // Ejercicio 11
    [HttpGet("products-by-client/{clientId}")]
    public async Task<IActionResult> GetProductsByClient(int clientId)
    {
        var products = await _unitOfWork.Orders.GetProductsByClientAsync(clientId);
        return Ok(products);
    }
}