using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace mimsAPI.Models;

public partial class ProductPackagingContext : DbContext
{
    public ProductPackagingContext()
    {
    }

    public ProductPackagingContext(DbContextOptions<ProductPackagingContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<Packaging> Packagings { get; set; }

    public virtual DbSet<PackagingItem> PackagingItems { get; set; }

    public virtual DbSet<PackagingType> PackagingTypes { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=MIMS_DB2;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Packaging>(entity =>
        {
            entity.HasIndex(e => e.ParentPackagingId, "IX_Packaging_ParentPackagingId").HasFilter("([ParentPackagingId] IS NOT NULL)");

            entity.HasIndex(e => e.ProductId, "IX_Packaging_ProductId").HasFilter("([ProductId] IS NOT NULL)");

            entity.Property(e => e.Quantity).HasDefaultValue(1, "DF_Packaging_Quantity");

            entity.HasOne(d => d.PackagingType).WithMany(p => p.Packagings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Packaging_PackagingType");

            entity.HasOne(d => d.ParentPackaging).WithMany(p => p.InverseParentPackaging).HasConstraintName("FK_Packaging_ParentPackaging");

            entity.HasOne(d => d.Product).WithMany(p => p.Packagings).HasConstraintName("FK_Packaging_Product");
        });

        modelBuilder.Entity<PackagingItem>(entity =>
        {
            entity.Property(e => e.Quantity).HasDefaultValue(1, "DF_PackagingItem_Quantity");

            entity.HasOne(d => d.Item).WithMany(p => p.PackagingItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PackagingItem_Item");

            entity.HasOne(d => d.Packaging).WithMany(p => p.PackagingItems).HasConstraintName("FK_PackagingItem_Packaging");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("(getdate())", "DF_Product_CreatedAt");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
