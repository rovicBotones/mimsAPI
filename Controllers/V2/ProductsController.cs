using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mimsAPI.DTOs.V2;
using mimsAPI.Models;

namespace mimsAPI.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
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
        _logger.LogInformation("Fetching all products with packaging hierarchy (v2)");

        var products = await _db.Products.ToListAsync();

        // Load all packagings in one query — children may have ProductId=null
        // so we cannot rely on product.Packagings navigation alone
        var allPackagings = await _db.Packagings
            .Include(pkg => pkg.PackagingType)
            .Include(pkg => pkg.PackagingItems)
                .ThenInclude(pi => pi.Item)
            .ToListAsync();

        var response = products.Select(p => new ProductResponse
        {
            ProductId = p.ProductId,
            ProductCode = p.ProductCode,
            ProductName = p.ProductName,
            CreatedAtUtc = p.CreatedAtUtc,
            Packagings = BuildTree(CollectProductPackagings(allPackagings, p.ProductId), null)
        }).ToList();

        _logger.LogInformation("Returned {Count} products with packaging hierarchy", response.Count);
        return Ok(response);
    }

    // BFS from root packagings (ProductId = productId, ParentPackagingId = null)
    // to collect root + all descendants, regardless of whether children have ProductId set.
    private static List<Packaging> CollectProductPackagings(List<Packaging> all, int productId)
    {
        var collected = new Dictionary<int, Packaging>();
        var queue = new Queue<int>();

        foreach (var root in all.Where(p => p.ProductId == productId && p.ParentPackagingId == null))
            queue.Enqueue(root.PackagingId);

        while (queue.Count > 0)
        {
            var id = queue.Dequeue();
            if (collected.ContainsKey(id)) continue;

            var pkg = all.FirstOrDefault(p => p.PackagingId == id);
            if (pkg is null) continue;

            collected[id] = pkg;

            foreach (var child in all.Where(p => p.ParentPackagingId == id))
                queue.Enqueue(child.PackagingId);
        }

        return [.. collected.Values];
    }

    private static List<PackagingResponse> BuildTree(IEnumerable<Packaging> all, int? parentId) =>
        all.Where(p => p.ParentPackagingId == parentId)
           .Select(p => new PackagingResponse
           {
               PackagingId = p.PackagingId,
               Label = p.Label,
               PackagingType = p.PackagingType.TypeName,
               Quantity = p.Quantity,
               Items = p.PackagingItems.Select(pi => new PackagingItemResponse
               {
                   ItemCode = pi.Item.ItemCode,
                   ItemName = pi.Item.ItemName,
                   Quantity = pi.Quantity
               }).ToList(),
               ChildPackagings = BuildTree(all, p.PackagingId)
           }).ToList();
}
