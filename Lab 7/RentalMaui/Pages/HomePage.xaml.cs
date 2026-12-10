using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using RentalMaui.Data;
using RentalMaui.Services;

namespace RentalMaui.Pages;

public record RegularClient(string FullName, string Phone, int RentalsCount);

public partial class HomePage : ContentPage, IRecipient<DataChangedMessage>
{
    private readonly IDbContextFactory<RentalContext> _dbFactory;
    private bool _loaded;

    public HomePage(IDbContextFactory<RentalContext> dbFactory)
    {
        InitializeComponent();
        _dbFactory = dbFactory;
        WeakReferenceMessenger.Default.Register(this);
    }

    public async void Receive(DataChangedMessage message) => await SafeDb.RunAsync(this, LoadAsync);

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
        await using var db = await _dbFactory.CreateDbContextAsync();

        ClientsCount.Text = (await db.Clients.CountAsync()).ToString();
        ProductsCount.Text = (await db.Products.CountAsync()).ToString();
        RentalsCount.Text = (await db.Rentals.CountAsync()).ToString();
        ActiveCount.Text = (await db.Rentals.CountAsync(r => r.ReturnDate == null)).ToString();

        RegularClientsList.ItemsSource = await db.Clients
            .Where(c => c.Rentals.Count >= 2)
            .OrderByDescending(c => c.Rentals.Count)
            .ThenBy(c => c.LastName)
            .Select(c => new RegularClient(c.LastName + " " + c.FirstName + " " + c.MiddleName, c.Phone, c.Rentals.Count))
            .ToListAsync();
    }

    private async void OnNewRentalClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(RentalEditPage));
}
