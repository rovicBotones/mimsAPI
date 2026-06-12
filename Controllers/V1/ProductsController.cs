using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mimsAPI.DTOs.V1;
using mimsAPI.Models;

namespace mimsAPI.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly ProductPackagingContext _db;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ProductPackagingContext db, ILogger<ProductsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        _logger.LogInformation("Fetching all products (v1)");

        var products = await _db.Products
            .Select(p => new ProductResponse
            {
                ProductId = p.ProductId,
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                CreatedAtUtc = p.CreatedAtUtc
            })
            .ToListAsync();

        _logger.LogInformation("Returned {Count} products", products.Count);
        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
    {
        if (await _db.Products.AnyAsync(p => p.ProductCode == request.ProductCode))
            return Conflict(new { message = "Product code already exists." });

        var product = new Product
        {
            ProductCode = request.ProductCode,
            ProductName = request.ProductName,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Product created: {ProductCode}", product.ProductCode);

        return CreatedAtAction(nameof(GetProducts), new ProductResponse
        {
            ProductId = product.ProductId,
            ProductCode = product.ProductCode,
            ProductName = product.ProductName,
            CreatedAtUtc = product.CreatedAtUtc
        });
    }
}
