using System;

namespace Orders.Data;

public class OrderView
{
    public int OrderId { get; set; }
    public string? CustomerName { get; set; }
    public DateOnly OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Status { get; set; }
}


