using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace mimsAPI.Models;

[Table("PackagingType")]
[Index("TypeName", Name = "UQ_PackagingType_TypeName", IsUnique = true)]
public partial class PackagingType
{
    [Key]
    public int PackagingTypeId { get; set; }

    [StringLength(50)]
    public string TypeName { get; set; } = null!;

    [InverseProperty("PackagingType")]
    public virtual ICollection<Packaging> Packagings { get; set; } = new List<Packaging>();
}
