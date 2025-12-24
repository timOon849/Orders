using Avalonia.Controls;
using Avalonia.Interactivity;
using Orders.Data;

namespace Orders;

public partial class ProductEditDialog : Window
{
    private readonly Product? _product;
    public bool Result { get; private set; } = false;

    public ProductEditDialog(Product? product = null)
    {
        InitializeComponent();
        _product = product;

        if (_product != null)
        {
            NameBox.Text = _product.ProductName;
            CategoryBox.Text = _product.Category ?? string.Empty;
            PriceBox.Text = _product.Price.ToString();
            StockBox.Text = _product.StockQuantity?.ToString() ?? "0";
        }
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            return;
        }

        if (!decimal.TryParse(PriceBox.Text, out var price))
        {
            return;
        }

        if (!int.TryParse(StockBox.Text, out var stock))
        {
            stock = 0;
        }

        var context = ConnectionClass.GetContext();

        if (_product != null)
        {
            _product.ProductName = NameBox.Text;
            _product.Category = string.IsNullOrWhiteSpace(CategoryBox.Text) ? null : CategoryBox.Text;
            _product.Price = price;
            _product.StockQuantity = stock;
            context.Products.Update(_product);
        }
        else
        {
            var newProduct = new Product
            {
                ProductName = NameBox.Text,
                Category = string.IsNullOrWhiteSpace(CategoryBox.Text) ? null : CategoryBox.Text,
                Price = price,
                StockQuantity = stock
            };
            context.Products.Add(newProduct);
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

