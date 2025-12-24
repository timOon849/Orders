using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Microsoft.EntityFrameworkCore;
using Orders.Data;
using System.Collections.Generic;
using System.Linq;

namespace Orders;

public partial class OrderItemsPage : UserControl
{
    private List<OrderItemView> _allOrderItems = new();
    private string _currentSearch = string.Empty;
    private string? _currentCategory = null;
    private string? _currentStatus = null;

    public OrderItemsPage()
    {
        InitializeComponent();
        LoadData();
        LoadFilters();
    }

    private void LoadData()
    {
        var context = ConnectionClass.GetContext();
        _allOrderItems = context.OrderItems
            .Include(oi => oi.Product)
            .Include(oi => oi.Order)
                .ThenInclude(o => o!.Customer)
            .Select(oi => new OrderItemView
            {
                OrderItemId = oi.OrderItemId,
                OrderId = oi.OrderId ?? 0,
                ProductName = oi.Product != null ? oi.Product.ProductName : null,
                Category = oi.Product != null ? oi.Product.Category : null,
                Quantity = oi.Quantity,
                Price = oi.Price,
                CustomerName = oi.Order != null && oi.Order.Customer != null 
                    ? $"{oi.Order.Customer.FirstName} {oi.Order.Customer.LastName}" 
                    : null,
                OrderDate = oi.Order != null ? oi.Order.OrderDate : default,
                OrderStatus = oi.Order != null ? oi.Order.Status : null
            })
            .ToList();
        ApplyFilters();
    }

    private void LoadFilters()
    {
        var categories = _allOrderItems
            .Where(oi => !string.IsNullOrEmpty(oi.Category))
            .Select(oi => oi.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        var statuses = _allOrderItems
            .Where(oi => !string.IsNullOrEmpty(oi.OrderStatus))
            .Select(oi => oi.OrderStatus!)
            .Distinct()
            .OrderBy(s => s)
            .ToList();

        CategoryFilter.ItemsSource = new List<string?> { null }.Concat(categories);
        CategoryFilter.SelectedIndex = 0;

        StatusFilter.ItemsSource = new List<string?> { null }.Concat(statuses);
        StatusFilter.SelectedIndex = 0;
    }

    private string? _sortColumn;
    private bool _sortAscending = true;

    private IEnumerable<OrderItemView> GetFilteredData()
    {
        IEnumerable<OrderItemView> filtered = _allOrderItems;

        if (!string.IsNullOrWhiteSpace(_currentSearch))
        {
            var search = _currentSearch.ToLower();
            filtered = filtered.Where(oi =>
                (oi.ProductName != null && oi.ProductName.ToLower().Contains(search)) ||
                (oi.CustomerName != null && oi.CustomerName.ToLower().Contains(search))
            );
        }

        if (_currentCategory != null)
        {
            filtered = filtered.Where(oi => oi.Category == _currentCategory);
        }

        if (_currentStatus != null)
        {
            filtered = filtered.Where(oi => oi.OrderStatus == _currentStatus);
        }

        return filtered;
    }

    private void ApplyFilters() => ApplySorting();

    private void ApplySorting()
    {
        var filtered = GetFilteredData();
        
        if (string.IsNullOrEmpty(_sortColumn))
        {
            DataGrid.ItemsSource = filtered.ToList();
            return;
        }

        var sorted = _sortColumn switch
        {
            "ProductName" or "Product Name" => _sortAscending ? filtered.OrderBy(oi => oi.ProductName ?? "") : filtered.OrderByDescending(oi => oi.ProductName ?? ""),
            "Category" => _sortAscending ? filtered.OrderBy(oi => oi.Category ?? "") : filtered.OrderByDescending(oi => oi.Category ?? ""),
            "Quantity" => _sortAscending ? filtered.OrderBy(oi => oi.Quantity) : filtered.OrderByDescending(oi => oi.Quantity),
            "Price" => _sortAscending ? filtered.OrderBy(oi => oi.Price) : filtered.OrderByDescending(oi => oi.Price),
            "TotalPrice" or "Total Price" => _sortAscending ? filtered.OrderBy(oi => oi.TotalPrice) : filtered.OrderByDescending(oi => oi.TotalPrice),
            "CustomerName" or "Customer Name" => _sortAscending ? filtered.OrderBy(oi => oi.CustomerName ?? "") : filtered.OrderByDescending(oi => oi.CustomerName ?? ""),
            "OrderDate" or "Order Date" => _sortAscending ? filtered.OrderBy(oi => oi.OrderDate) : filtered.OrderByDescending(oi => oi.OrderDate),
            _ => filtered
        };

        DataGrid.ItemsSource = sorted.ToList();
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        _currentSearch = SearchBox.Text ?? string.Empty;
        ApplyFilters();
    }

    private void CategoryFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _currentCategory = CategoryFilter.SelectedItem as string;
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
        CategoryFilter.SelectedIndex = 0;
        StatusFilter.SelectedIndex = 0;
        _currentSearch = string.Empty;
        _currentCategory = null;
        _currentStatus = null;
        ApplyFilters();
    }

    private void DataGrid_Sorting(object? sender, DataGridColumnEventArgs e)
    {
        e.Handled = true;
        if (e.Column == null) return;
        
        var columnName = e.Column.Header?.ToString() ?? "";
        if (_sortColumn == columnName)
            _sortAscending = !_sortAscending;
        else
        {
            _sortColumn = columnName;
            _sortAscending = true;
        }
        
        SortButton.Content = _sortAscending ? "↑ Сортировка" : "↓ Сортировка";
        ApplySorting();
    }

    private async void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new OrderItemEditDialog();
        await dialog.ShowDialog(this.FindAncestorOfType<Window>());
        if (dialog.Result)
        {
            LoadData();
            LoadFilters();
        }
    }

    private async void EditButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataGrid.SelectedItem is OrderItemView orderItemView)
        {
            var context = ConnectionClass.GetContext();
            var orderItem = context.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                .FirstOrDefault(oi => oi.OrderItemId == orderItemView.OrderItemId);

            if (orderItem != null)
            {
                var dialog = new OrderItemEditDialog(orderItem);
                await dialog.ShowDialog(this.FindAncestorOfType<Window>());
                if (dialog.Result)
                {
                    LoadData();
                    LoadFilters();
                }
            }
        }
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataGrid.SelectedItem is not OrderItemView orderItemView) return;
        
        var context = ConnectionClass.GetContext();
        var orderItem = context.OrderItems.FirstOrDefault(oi => oi.OrderItemId == orderItemView.OrderItemId);
        if (orderItem == null) return;
        
        context.OrderItems.Remove(orderItem);
        context.SaveChanges();
        LoadData();
        LoadFilters();
    }

    private void SortButton_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_sortColumn))
        {
            _sortColumn = "ProductName";
            _sortAscending = true;
        }
        else
        {
            _sortAscending = !_sortAscending;
        }
        SortButton.Content = _sortAscending ? "↑ Сортировка" : "↓ Сортировка";
        ApplySorting();
    }

}

