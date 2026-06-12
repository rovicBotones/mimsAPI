using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace mimsAPI.Models;

[Table("Item")]
[Index("ItemName", Name = "IX_Item_ItemName")]
[Index("ItemCode", Name = "UQ_Item_ItemCode", IsUnique = true)]
public partial class Item
{
    [Key]
    public int ItemId { get; set; }

    [StringLength(50)]
    public string ItemCode { get; set; } = null!;

    [StringLength(200)]
    public string ItemName { get; set; } = null!;

    [InverseProperty("Item")]
    public virtual ICollection<PackagingItem> PackagingItems { get; set; } = new List<PackagingItem>();
}
