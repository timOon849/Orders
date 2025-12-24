using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Microsoft.EntityFrameworkCore;
using Orders.Data;
using System.Collections.Generic;
using System.Linq;

namespace Orders;

public partial class CustomersPage : UserControl
{
    private List<CustomerView> _allCustomers = new();
    private string _currentSearch = string.Empty;
    private string? _currentCity = null;

    public CustomersPage()
    {
        InitializeComponent();
        LoadData();
        LoadCities();
    }

    private void LoadData()
    {
        var context = ConnectionClass.GetContext();
        _allCustomers = context.Customers.Select(c => new CustomerView
        {
            CustomerId = c.CustomerId,
            FirstName = c.FirstName,
            LastName = c.LastName,
            Email = c.Email,
            Phone = c.Phone,
            City = c.City,
            RegistrationDate = c.RegistrationDate
        }).ToList();
        ApplyFilters();
    }

    private void LoadCities()
    {
        var cities = _allCustomers
            .Where(c => !string.IsNullOrEmpty(c.City))
            .Select(c => c.City!)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        CityFilter.ItemsSource = new List<string?> { null }.Concat(cities);
        CityFilter.SelectedIndex = 0;
    }

    private string? _sortColumn;
    private bool _sortAscending = true;

    private IEnumerable<CustomerView> GetFilteredData()
    {
        IEnumerable<CustomerView> filtered = _allCustomers;

        if (!string.IsNullOrWhiteSpace(_currentSearch))
        {
            var search = _currentSearch.ToLower();
            filtered = filtered.Where(c =>
                (c.FirstName != null && c.FirstName.ToLower().Contains(search)) ||
                (c.LastName != null && c.LastName.ToLower().Contains(search)) ||
                (c.Email != null && c.Email.ToLower().Contains(search))
            );
        }

        if (_currentCity != null)
        {
            filtered = filtered.Where(c => c.City == _currentCity);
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
            "FirstName" or "First Name" => _sortAscending ? filtered.OrderBy(c => c.FirstName) : filtered.OrderByDescending(c => c.FirstName),
            "LastName" or "Last Name" => _sortAscending ? filtered.OrderBy(c => c.LastName) : filtered.OrderByDescending(c => c.LastName),
            "Email" => _sortAscending ? filtered.OrderBy(c => c.Email) : filtered.OrderByDescending(c => c.Email),
            "City" => _sortAscending ? filtered.OrderBy(c => c.City ?? "") : filtered.OrderByDescending(c => c.City ?? ""),
            _ => filtered
        };

        DataGrid.ItemsSource = sorted.ToList();
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        _currentSearch = SearchBox.Text ?? string.Empty;
        ApplyFilters();
    }

    private void CityFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _currentCity = CityFilter.SelectedItem as string;
        ApplyFilters();
    }

    private void ResetFilters_Click(object? sender, RoutedEventArgs e)
    {
        SearchBox.Text = string.Empty;
        CityFilter.SelectedIndex = 0;
        _currentSearch = string.Empty;
        _currentCity = null;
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
        var dialog = new CustomerEditDialog();
        await dialog.ShowDialog(this.FindAncestorOfType<Window>());
        if (dialog.Result)
        {
            LoadData();
            LoadCities();
        }
    }

    private async void EditButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataGrid.SelectedItem is CustomerView customerView)
        {
            var context = ConnectionClass.GetContext();
            var customer = context.Customers.FirstOrDefault(c => c.CustomerId == customerView.CustomerId);
            if (customer != null)
            {
                var dialog = new CustomerEditDialog(customer);
                await dialog.ShowDialog(this.FindAncestorOfType<Window>());
                if (dialog.Result)
                {
                    LoadData();
                    LoadCities();
                }
            }
        }
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataGrid.SelectedItem is not CustomerView customerView) return;
        
        var context = ConnectionClass.GetContext();
        var customerWithRelations = context.Customers
            .Include(c => c.Orders)
                .ThenInclude(o => o.OrderItems)
            .Include(c => c.Users)
            .FirstOrDefault(c => c.CustomerId == customerView.CustomerId);
        
        if (customerWithRelations == null) return;
        
        foreach (var order in customerWithRelations.Orders)
        {
            context.OrderItems.RemoveRange(order.OrderItems);
        }
        context.Orders.RemoveRange(customerWithRelations.Orders);
        context.Users.RemoveRange(customerWithRelations.Users);
        context.Customers.Remove(customerWithRelations);
        context.SaveChanges();
        LoadData();
        LoadCities();
    }

    private void SortButton_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_sortColumn))
        {
            _sortColumn = "FirstName";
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

