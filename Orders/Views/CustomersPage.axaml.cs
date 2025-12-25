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
    private bool _sortAscending = true;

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

    private void ApplyFilters() => ApplySorting();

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
            ? filtered.OrderBy(c => c.FirstName).ToList()
            : filtered.OrderByDescending(c => c.FirstName).ToList();
    }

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
}
