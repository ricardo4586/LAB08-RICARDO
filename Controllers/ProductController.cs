using lab08_ricardoquispe.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lab08_ricardoquispe.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Ejercicio 2
    [HttpGet("by-price/{price}")]
    public async Task<IActionResult> GetByPrice(decimal price)
    {
        var products = await _unitOfWork.Products.GetByPriceGreaterThanAsync(price);
        return Ok(products);
    }

    // Ejercicio 5
    [HttpGet("most-expensive")]
    public async Task<IActionResult> GetMostExpensive()
    {
        var product = await _unitOfWork.Products.GetMostExpensiveAsync();
        return Ok(product);
    }

    // Ejercicio 7
    [HttpGet("average-price")]
    public async Task<IActionResult> GetAveragePrice()
    {
        var average = await _unitOfWork.Products.GetAveragePriceAsync();
        return Ok(new { AveragePrice = average });
    }

    // Ejercicio 8
    [HttpGet("without-description")]
    public async Task<IActionResult> GetWithoutDescription()
    {
        var products = await _unitOfWork.Products.GetProductsWithoutDescriptionAsync();
        return Ok(products);
    }
}