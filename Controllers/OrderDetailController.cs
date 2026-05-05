using lab08_ricardoquispe.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lab08_ricardoquispe.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderDetailController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderDetailController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Ejercicio 3
    [HttpGet("by-order/{orderId}")]
    public async Task<IActionResult> GetProductsByOrder(int orderId)
    {
        var details = await _unitOfWork.OrderDetails.GetProductsByOrderAsync(orderId);
        return Ok(details);
    }

    // Ejercicio 4
    [HttpGet("total-quantity/{orderId}")]
    public async Task<IActionResult> GetTotalQuantity(int orderId)
    {
        var total = await _unitOfWork.OrderDetails.GetTotalQuantityByOrderAsync(orderId);
        return Ok(new { OrderId = orderId, TotalQuantity = total });
    }

    // Ejercicio 10
    [HttpGet("all-with-details")]
    public async Task<IActionResult> GetAllOrdersWithDetails()
    {
        var details = await _unitOfWork.OrderDetails.GetAllOrdersWithDetailsAsync();
        return Ok(details);
    }

    // Ejercicio 12
    [HttpGet("clients-by-product/{productId}")]
    public async Task<IActionResult> GetClientsByProduct(int productId)
    {
        var clients = await _unitOfWork.OrderDetails.GetClientsByProductAsync(productId);
        return Ok(clients);
    }
}