using System;

namespace Orders.Data;

public class ProductView
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public int? StockQuantity { get; set; }
    public DateOnly? CreatedDate { get; set; }
}


