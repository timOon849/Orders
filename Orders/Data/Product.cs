using System;
using System.Collections.Generic;

namespace Orders.Data;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Category { get; set; }

    public decimal Price { get; set; }

    public int? StockQuantity { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
