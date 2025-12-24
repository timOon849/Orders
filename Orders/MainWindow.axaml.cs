using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Orders
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ListsContentControl.Content = new AuthControl();
        }

        private void ShowProducts_Click(object? sender, RoutedEventArgs e)
        {
            ListsContentControl.Content = new ProductsPage();
        }

        private void ShowCustomers_Click(object? sender, RoutedEventArgs e)
        {
            ListsContentControl.Content = new CustomersPage();
        }

        private void ShowOrders_Click(object? sender, RoutedEventArgs e)
        {
            ListsContentControl.Content = new OrdersPage();
        }

        private void ShowOrderItems_Click(object? sender, RoutedEventArgs e)
        {
            ListsContentControl.Content = new OrderItemsPage();
        }

        private void LogoutButton_Click(object? sender, RoutedEventArgs e)
        {
            NavPanel.IsVisible = false;
            ListsContentControl.Content = new AuthControl();
        }
    }
}