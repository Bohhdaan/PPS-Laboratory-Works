using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using RentalMaui.Data;
using RentalMaui.Models;
using RentalMaui.Services;

namespace RentalMaui.Pages;

public partial class ProductsPage : ContentPage, IRecipient<DataChangedMessage>
{
    private readonly IDbContextFactory<RentalContext> _dbFactory;

    public ProductsPage(IDbContextFactory<RentalContext> dbFactory)
    {
        InitializeComponent();
        _dbFactory = dbFactory;
        WeakReferenceMessenger.Default.Register(this);
    }

    // Отримує повідомлення від форм і оновлює список
    public async void Receive(DataChangedMessage message) => await SafeDb.RunAsync(this, LoadAsync);

    private bool _loaded;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_loaded)
        {
            _loaded = true;
            await SafeDb.RunAsync(this, LoadAsync);
        }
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

    private async void OnSearchChanged(object? sender, TextChangedEventArgs e) => await SafeDb.RunAsync(this, LoadAsync);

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
