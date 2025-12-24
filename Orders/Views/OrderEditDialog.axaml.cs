using Avalonia.Controls;
using Avalonia.Interactivity;
using Orders.Data;
using System;
using System.Linq;

namespace Orders;

public partial class OrderEditDialog : Window
{
    private readonly Order? _order;
    public bool Result { get; private set; }

    public OrderEditDialog(Order? order = null)
    {
        InitializeComponent();
        _order = order;

        var context = ConnectionClass.GetContext();
        var customers = context.Customers.ToList();
        CustomerCombo.ItemsSource = customers;

        if (_order != null)
        {
            CustomerCombo.SelectedItem = customers.FirstOrDefault(c => c.CustomerId == _order.CustomerId).FirstName;
            OrderDatePicker.SelectedDate = new DateTimeOffset(_order.OrderDate.ToDateTime(TimeOnly.MinValue));
            TotalAmountBox.Text = _order.TotalAmount.ToString();
            StatusBox.Text = _order.Status ?? string.Empty;
        }
        else
        {
            OrderDatePicker.SelectedDate = DateTimeOffset.Now;
        }
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (CustomerCombo.SelectedItem is not Customer customer) return;
        if (!decimal.TryParse(TotalAmountBox.Text, out var totalAmount)) return;
        if (OrderDatePicker.SelectedDate == null) return;

        var context = ConnectionClass.GetContext();
        var orderDate = DateOnly.FromDateTime(OrderDatePicker.SelectedDate.Value.DateTime);

        if (_order != null)
        {
            _order.CustomerId = customer.CustomerId;
            _order.OrderDate = orderDate;
            _order.TotalAmount = totalAmount;
            _order.Status = string.IsNullOrWhiteSpace(StatusBox.Text) ? null : StatusBox.Text;
        }
        else
        {
            context.Orders.Add(new Order
            {
                CustomerId = customer.CustomerId,
                OrderDate = orderDate,
                TotalAmount = totalAmount,
                Status = string.IsNullOrWhiteSpace(StatusBox.Text) ? null : StatusBox.Text
            });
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

