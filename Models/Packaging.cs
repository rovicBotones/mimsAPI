using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace mimsAPI.Models;

[Table("Packaging")]
public partial class Packaging
{
    [Key]
    public int PackagingId { get; set; }

    public int? ProductId { get; set; }

    public int? ParentPackagingId { get; set; }

    public int PackagingTypeId { get; set; }

    [StringLength(200)]
    public string Label { get; set; } = null!;

    public int Quantity { get; set; }

    [InverseProperty("ParentPackaging")]
    public virtual ICollection<Packaging> InverseParentPackaging { get; set; } = new List<Packaging>();

    [InverseProperty("Packaging")]
    public virtual ICollection<PackagingItem> PackagingItems { get; set; } = new List<PackagingItem>();

    [ForeignKey("PackagingTypeId")]
    [InverseProperty("Packagings")]
    public virtual PackagingType PackagingType { get; set; } = null!;

    [ForeignKey("ParentPackagingId")]
    [InverseProperty("InverseParentPackaging")]
    public virtual Packaging? ParentPackaging { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("Packagings")]
    public virtual Product? Product { get; set; }
}
