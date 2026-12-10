using Microsoft.EntityFrameworkCore;
using RentalMaui.Data;
using RentalMaui.Models;

namespace RentalMaui.Pages;

public partial class ProductsPage : ContentPage
{
    private readonly IDbContextFactory<RentalContext> _dbFactory;

    public ProductsPage(IDbContextFactory<RentalContext> dbFactory)
    {
        InitializeComponent();
        _dbFactory = dbFactory;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        var text = SearchBox.Text?.Trim() ?? "";

        await using var db = await _dbFactory.CreateDbContextAsync();
        var products = await db.Products
            .AsNoTracking()
            .Include(p => p.Rentals)
            .Where(p => text == "" || p.Name.Contains(text))
            .OrderBy(p => p.Name)
            .ToListAsync();

        ProductsList.ItemsSource = products;
        CountLabel.Text = $"Усього товарів: {products.Count}";
    }

    private async void OnSearchChanged(object? sender, TextChangedEventArgs e) => await LoadAsync();

    private async void OnAddClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ProductEditPage));

    private async void OnProductSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Product product)
        {
            ProductsList.SelectedItem = null;
            await Shell.Current.GoToAsync($"{nameof(ProductEditPage)}?id={product.ProductId}");
        }
    }
}
