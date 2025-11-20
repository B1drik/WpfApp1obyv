using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class ProductDisplay
{
    public int Id { get; set; }

    public string ArticleNumber { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Unit { get; set; }

    public decimal Price { get; set; }

    public string? Supplier { get; set; }

    public string? Manufacturer { get; set; }

    public string? Category { get; set; }

    public decimal? Discount { get; set; }

    public int? StockQuantity { get; set; }

    public string? Description { get; set; }

    public string? ImagePath { get; set; }

    public decimal? DiscountedPrice { get; set; }

    public int HasHighDiscount { get; set; }

    public int HasAnyDiscount { get; set; }

    public int IsOutOfStock { get; set; }
}
