using System;

namespace Orders.Data;

public class OrderItemView
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public string? ProductName { get; set; }
    public string? Category { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal TotalPrice => Quantity * Price;
    public string? CustomerName { get; set; }
    public DateOnly OrderDate { get; set; }
    public string? OrderStatus { get; set; }
}


