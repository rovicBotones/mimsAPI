namespace mimsAPI.DTOs.V2;

public class ProductResponse
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = null!;
    public string ProductName { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
    public List<PackagingResponse> Packagings { get; set; } = new();
}

public class PackagingResponse
{
    public int PackagingId { get; set; }
    public string Label { get; set; } = null!;
    public string PackagingType { get; set; } = null!;
    public int Quantity { get; set; }
    public List<PackagingItemResponse> Items { get; set; } = new();
    public List<PackagingResponse> ChildPackagings { get; set; } = new();
}

public class PackagingItemResponse
{
    public string ItemCode { get; set; } = null!;
    public string ItemName { get; set; } = null!;
    public int Quantity { get; set; }
}
