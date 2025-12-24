using Avalonia.Controls;
using Avalonia.Interactivity;
using Orders.Data;
using System.Linq;

namespace Orders;

public partial class OrderItemEditDialog : Window
{
    private readonly OrderItem? _orderItem;
    public bool Result { get; private set; } = false;

    public OrderItemEditDialog(OrderItem? orderItem = null)
    {
        InitializeComponent();
        _orderItem = orderItem;

        var context = ConnectionClass.GetContext();
        var orders = context.Orders.ToList();
        var products = context.Products.ToList();

        OrderCombo.ItemsSource = orders;
        ProductCombo.ItemsSource = products;

        if (_orderItem != null)
        {
            OrderCombo.SelectedItem = orders.FirstOrDefault(o => o.OrderId == _orderItem.OrderId);
            ProductCombo.SelectedItem = products.FirstOrDefault(p => p.ProductId == _orderItem.ProductId);
            QuantityBox.Text = _orderItem.Quantity.ToString();
            PriceBox.Text = _orderItem.Price.ToString();
        }
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (OrderCombo.SelectedItem is not Order order) return;
        if (ProductCombo.SelectedItem is not Product product) return;

        if (!int.TryParse(QuantityBox.Text, out var quantity))
        {
            return;
        }

        if (!decimal.TryParse(PriceBox.Text, out var price))
        {
            return;
        }

        var context = ConnectionClass.GetContext();

        if (_orderItem != null)
        {
            _orderItem.OrderId = order.OrderId;
            _orderItem.ProductId = product.ProductId;
            _orderItem.Quantity = quantity;
            _orderItem.Price = price;
        }
        else
        {
            var newOrderItem = new OrderItem
            {
                OrderId = order.OrderId,
                ProductId = product.ProductId,
                Quantity = quantity,
                Price = price
            };
            context.OrderItems.Add(newOrderItem);
        }

        context.SaveChanges();
        Result = true;
        Close();
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}

