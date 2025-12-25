using Avalonia.Controls;
using Avalonia.Interactivity;
using Orders.Data;

namespace Orders;

public partial class CustomerEditDialog : Window
{
    private readonly Customer? _customer;
    public bool Result { get; private set; } = false;

    public CustomerEditDialog(Customer? customer = null)
    {
        InitializeComponent();
        _customer = customer;

        if (_customer != null)
        {
            FirstNameBox.Text = _customer.FirstName;
            LastNameBox.Text = _customer.LastName;
            EmailBox.Text = _customer.Email;
            PhoneBox.Text = _customer.Phone ?? string.Empty;
            CityBox.Text = _customer.City ?? string.Empty;
        }
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FirstNameBox.Text) || 
            string.IsNullOrWhiteSpace(LastNameBox.Text) ||
            string.IsNullOrWhiteSpace(EmailBox.Text))
        {
            return;
        }

        var context = ConnectionClass.GetContext();

        if (_customer != null)
        {
            _customer.FirstName = FirstNameBox.Text;
            _customer.LastName = LastNameBox.Text;
            _customer.Email = EmailBox.Text;
            _customer.Phone = string.IsNullOrWhiteSpace(PhoneBox.Text) ? null : PhoneBox.Text;
            _customer.City = string.IsNullOrWhiteSpace(CityBox.Text) ? null : CityBox.Text;
            context.Customers.Update(_customer);
        }
        else
        {
            var newCustomer = new Customer
            {
                FirstName = FirstNameBox.Text,
                LastName = LastNameBox.Text,
                Email = EmailBox.Text,
                Phone = string.IsNullOrWhiteSpace(PhoneBox.Text) ? null : PhoneBox.Text,
                City = string.IsNullOrWhiteSpace(CityBox.Text) ? null : CityBox.Text
            };
            context.Customers.Add(newCustomer);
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


