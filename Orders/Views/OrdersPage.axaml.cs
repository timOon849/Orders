using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Microsoft.EntityFrameworkCore;
using Orders.Data;
using System.Collections.Generic;
using System.Linq;

namespace Orders;

public partial class OrdersPage : UserControl
{
    private List<OrderView> _allOrders = new();
    private string _currentSearch = string.Empty;
    private string? _currentStatus = null;
    private bool _sortAscending = true;

    public OrdersPage()
    {
        InitializeComponent();
        LoadData();
        LoadStatuses();
    }

    private void LoadData()
    {
        var context = ConnectionClass.GetContext();
        _allOrders = context.Orders
            .Include(o => o.Customer)
            .Select(o => new OrderView
            {
                OrderId = o.OrderId,
                CustomerName = o.Customer != null ? $"{o.Customer.FirstName} {o.Customer.LastName}" : null,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status
            })
            .ToList();
        ApplyFilters();
    }

    private void LoadStatuses()
    {
        var statuses = _allOrders
            .Where(o => !string.IsNullOrEmpty(o.Status))
            .Select(o => o.Status!)
            .Distinct()
            .OrderBy(s => s)
            .ToList();

        StatusFilter.ItemsSource = new List<string?> { null }.Concat(statuses);
        StatusFilter.SelectedIndex = 0;
    }

    private void ApplyFilters() => ApplySorting();

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        _currentSearch = SearchBox.Text ?? string.Empty;
        ApplyFilters();
    }

    private void StatusFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _currentStatus = StatusFilter.SelectedItem as string;
        ApplyFilters();
    }

    private void ResetFilters_Click(object? sender, RoutedEventArgs e)
    {
        SearchBox.Text = string.Empty;
        StatusFilter.SelectedIndex = 0;
        _currentSearch = string.Empty;
        _currentStatus = null;
        _sortAscending = true;
        SortButton.Content = "↑ Сортировка";
        ApplyFilters();
    }

    private void SortButton_Click(object? sender, RoutedEventArgs e)
    {
        _sortAscending = !_sortAscending;
        SortButton.Content = _sortAscending ? "↑ Сортировка" : "↓ Сортировка";
        ApplySorting();
    }

    private void DataGrid_Sorting(object? sender, DataGridColumnEventArgs e)
    {
        e.Handled = true;
        _sortAscending = !_sortAscending;
        ApplySorting();
    }

    private void ApplySorting()
    {
        var filtered = GetFilteredData();
        DataGrid.ItemsSource = _sortAscending 
            ? filtered.OrderBy(o => o.OrderDate).ToList()
            : filtered.OrderByDescending(o => o.OrderDate).ToList();
    }

    private IEnumerable<OrderView> GetFilteredData()
    {
        IEnumerable<OrderView> filtered = _allOrders;

        if (!string.IsNullOrWhiteSpace(_currentSearch))
        {
            var search = _currentSearch.ToLower();
            filtered = filtered.Where(o =>
                (o.Status != null && o.Status.ToLower().Contains(search)) ||
                (o.CustomerName != null && o.CustomerName.ToLower().Contains(search))
            );
        }

        if (_currentStatus != null)
        {
            filtered = filtered.Where(o => o.Status == _currentStatus);
        }

        return filtered;
    }

    private async void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new OrderEditDialog();
        await dialog.ShowDialog(this.FindAncestorOfType<Window>());
        if (dialog.Result)
        {
            LoadData();
            LoadStatuses();
        }
    }

    private async void EditButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataGrid.SelectedItem is OrderView orderView)
        {
            var context = ConnectionClass.GetContext();
            var order = context.Orders.FirstOrDefault(o => o.OrderId == orderView.OrderId);
            if (order != null)
            {
                var dialog = new OrderEditDialog(order);
                await dialog.ShowDialog(this.FindAncestorOfType<Window>());
                if (dialog.Result)
                {
                    LoadData();
                    LoadStatuses();
                }
            }
        }
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataGrid.SelectedItem is not OrderView orderView) return;
        
        var context = ConnectionClass.GetContext();
        var orderWithItems = context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefault(o => o.OrderId == orderView.OrderId);
        
        if (orderWithItems == null) return;
        
        context.OrderItems.RemoveRange(orderWithItems.OrderItems);
        context.Orders.Remove(orderWithItems);
        context.SaveChanges();
        LoadData();
        LoadStatuses();
    }
}
