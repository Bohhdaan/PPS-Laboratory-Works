using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using RentalMaui.Data;
using RentalMaui.Models;
using RentalMaui.Services;

namespace RentalMaui.Pages;

public partial class ClientsPage : ContentPage, IRecipient<DataChangedMessage>
{
    private readonly IDbContextFactory<RentalContext> _dbFactory;

    public ClientsPage(IDbContextFactory<RentalContext> dbFactory)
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
        var clients = await db.Clients
            .AsNoTracking()
            .Include(c => c.Rentals)
            .Where(c => text == "" || c.LastName.Contains(text) || c.FirstName.Contains(text) || c.Phone.Contains(text))
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToListAsync();

        ClientsList.ItemsSource = clients;
        CountLabel.Text = $"Усього клієнтів: {clients.Count}";
    }

    private async void OnSearchChanged(object? sender, TextChangedEventArgs e) => await SafeDb.RunAsync(this, LoadAsync);

    private async void OnAddClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ClientEditPage));

    private async void OnClientSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Client client)
        {
            ClientsList.SelectedItem = null;
            await Shell.Current.GoToAsync($"{nameof(ClientEditPage)}?id={client.ClientId}");
        }
    }
}
