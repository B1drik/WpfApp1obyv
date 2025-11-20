using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WpfApp1.Models;

public partial class Obyvlaba2Context : DbContext
{
    public Obyvlaba2Context()
    {
    }

    public Obyvlaba2Context(DbContextOptions<Obyvlaba2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductDisplay> ProductDisplays { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=dbsrv\\dub2024;Database=obyvlaba2;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Products__3214EC07AB4A44E6");

            entity.HasIndex(e => e.ArticleNumber, "IX_Products_ArticleNumber");

            entity.HasIndex(e => e.Category, "IX_Products_Category");

            entity.HasIndex(e => e.Discount, "IX_Products_Discount");

            entity.HasIndex(e => e.Manufacturer, "IX_Products_Manufacturer");

            entity.HasIndex(e => e.Price, "IX_Products_Price");

            entity.HasIndex(e => e.StockQuantity, "IX_Products_StockQuantity");

            entity.Property(e => e.ArticleNumber).HasMaxLength(20);
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Discount).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ImagePath).HasMaxLength(255);
            entity.Property(e => e.Manufacturer).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Supplier).HasMaxLength(50);
            entity.Property(e => e.Unit).HasMaxLength(20);
        });

        modelBuilder.Entity<ProductDisplay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ProductDisplay");

            entity.Property(e => e.ArticleNumber).HasMaxLength(20);
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Discount).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.DiscountedPrice).HasColumnType("decimal(29, 8)");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ImagePath).HasMaxLength(255);
            entity.Property(e => e.Manufacturer).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Supplier).HasMaxLength(50);
            entity.Property(e => e.Unit).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
