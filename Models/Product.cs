using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace mimsAPI.Models;

[Table("Product")]
[Index("ProductCode", Name = "UQ_Product_ProductCode", IsUnique = true)]
public partial class Product
{
    [Key]
    public int ProductId { get; set; }

    [StringLength(50)]
    public string ProductCode { get; set; } = null!;

    [StringLength(200)]
    public string ProductName { get; set; } = null!;

    [Precision(0)]
    public DateTime CreatedAtUtc { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<Packaging> Packagings { get; set; } = new List<Packaging>();
}
