using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace mimsAPI.Models;

[Table("PackagingItem")]
[Index("ItemId", Name = "IX_PackagingItem_ItemId")]
[Index("PackagingId", Name = "IX_PackagingItem_PackagingId")]
[Index("PackagingId", "ItemId", Name = "UQ_PackagingItem_Packaging_Item", IsUnique = true)]
public partial class PackagingItem
{
    [Key]
    public int PackagingItemId { get; set; }

    public int PackagingId { get; set; }

    public int ItemId { get; set; }

    public int Quantity { get; set; }

    [ForeignKey("ItemId")]
    [InverseProperty("PackagingItems")]
    public virtual Item Item { get; set; } = null!;

    [ForeignKey("PackagingId")]
    [InverseProperty("PackagingItems")]
    public virtual Packaging Packaging { get; set; } = null!;
}
