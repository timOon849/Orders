using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Orders.Data;
using System.Collections.Generic;
using System.Linq;

namespace Orders;

public partial class ProductsPage : UserControl
{
    private List<ProductView> _allProducts = new();
    private string _currentSearch = string.Empty;
    private string? _currentCategory = null;

    public ProductsPage()
    {
        InitializeComponent();
        LoadData();
        LoadCategories();
    }

    private void LoadData()
    {
        var context = ConnectionClass.GetContext();
        _allProducts = context.Products.Select(p => new ProductView
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Category = p.Category,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            CreatedDate = p.CreatedDate
        }).ToList();
        ApplyFilters();
    }

    private void LoadCategories()
    {
        var categories = _allProducts
            .Where(p => !string.IsNullOrEmpty(p.Category))
            .Select(p => p.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        CategoryFilter.ItemsSource = new List<string?> { null }.Concat(categories);
        CategoryFilter.SelectedIndex = 0;
    }

    private void ApplyFilters() => ApplySorting();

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

    private void ResetFilters_Click(object? sender, RoutedEventArgs e)
    {
        SearchBox.Text = string.Empty;
        CategoryFilter.SelectedIndex = 0;
        _currentSearch = string.Empty;
        _currentCategory = null;
        _sortColumn = null;
        ApplyFilters();
    }

    private string? _sortColumn;
    private bool _sortAscending = true;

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
            "ProductName" or "Product Id" => _sortAscending ? filtered.OrderBy(p => p.ProductName) : filtered.OrderByDescending(p => p.ProductName),
            "Category" => _sortAscending ? filtered.OrderBy(p => p.Category ?? "") : filtered.OrderByDescending(p => p.Category ?? ""),
            "Price" => _sortAscending ? filtered.OrderBy(p => p.Price) : filtered.OrderByDescending(p => p.Price),
            "StockQuantity" or "Stock Quantity" => _sortAscending ? filtered.OrderBy(p => p.StockQuantity ?? 0) : filtered.OrderByDescending(p => p.StockQuantity ?? 0),
            _ => filtered
        };
        DataGrid.ItemsSource = sorted.ToList();
    }

    private IEnumerable<ProductView> GetFilteredData()
    {
        IEnumerable<ProductView> filtered = _allProducts;

        if (!string.IsNullOrWhiteSpace(_currentSearch))
        {
            var search = _currentSearch.ToLower();
            filtered = filtered.Where(p =>
                (p.ProductName != null && p.ProductName.ToLower().Contains(search)) ||
                (p.Category != null && p.Category.ToLower().Contains(search))
            );
        }

        if (_currentCategory != null)
        {
            filtered = filtered.Where(p => p.Category == _currentCategory);
        }

        return filtered;
    }

    private async void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new ProductEditDialog();
        await dialog.ShowDialog(this.FindAncestorOfType<Window>());
        if (dialog.Result)
        {
            LoadData();
            LoadCategories();
        }
    }

    private async void EditButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataGrid.SelectedItem is ProductView productView)
        {
            var context = ConnectionClass.GetContext();
            var product = context.Products.FirstOrDefault(p => p.ProductId == productView.ProductId);
            if (product != null)
            {
                var dialog = new ProductEditDialog(product);
                await dialog.ShowDialog(this.FindAncestorOfType<Window>());
                if (dialog.Result)
                {
                    LoadData();
                    LoadCategories();
                }
            }
        }
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataGrid.SelectedItem is not ProductView productView) return;
        
        var context = ConnectionClass.GetContext();
        var product = context.Products.FirstOrDefault(p => p.ProductId == productView.ProductId);
        if (product == null) return;
        
        var orderItems = context.OrderItems.Where(oi => oi.ProductId == product.ProductId).ToList();
        context.OrderItems.RemoveRange(orderItems);
        context.Products.Remove(product);
        context.SaveChanges();
        LoadData();
        LoadCategories();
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

