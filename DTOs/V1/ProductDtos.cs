using System.ComponentModel.DataAnnotations;

namespace mimsAPI.DTOs.V1;

public class ProductResponse
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = null!;
    public string ProductName { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
}

public class CreateProductRequest
{
    [Required][StringLength(50)] public string ProductCode { get; set; } = null!;
    [Required][StringLength(200)] public string ProductName { get; set; } = null!;
}
