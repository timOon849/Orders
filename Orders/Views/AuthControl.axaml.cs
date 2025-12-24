using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Orders.Data;
using System.Linq;

namespace Orders;

public partial class AuthControl : UserControl
{
    public AuthControl()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ErrorTxt.Text = string.Empty;

        var username = LoginTxt.Text?.Trim();
        var password = PassTxt.Text;

        if (string.IsNullOrWhiteSpace(username))
        {
            ErrorTxt.Text = "Введите логин";
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            ErrorTxt.Text = "Введите пароль";
            return;
        }

        var context = ConnectionClass.GetContext();
        var user = context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

        if (user == null)
        {
            ErrorTxt.Text = "Неверный логин или пароль";
            return;
        }

        var mainWindow = this.FindAncestorOfType<MainWindow>();
        if (mainWindow != null)
        {
            mainWindow.NavPanel.IsVisible = true;
            mainWindow.ListsContentControl.Content = new ProductsPage();
        }
    }
}