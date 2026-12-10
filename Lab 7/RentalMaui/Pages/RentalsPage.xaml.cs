using Microsoft.EntityFrameworkCore;
using RentalMaui.Data;
using RentalMaui.Models;

namespace RentalMaui.Pages;

public partial class RentalsPage : ContentPage
{
    private readonly IDbContextFactory<RentalContext> _dbFactory;

    public RentalsPage(IDbContextFactory<RentalContext> dbFactory)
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
        var activeOnly = ActiveOnly.IsChecked;

        await using var db = await _dbFactory.CreateDbContextAsync();
        var rentals = await db.Rentals
            .AsNoTracking()
            .Include(r => r.Client)
            .Include(r => r.Product)
            .Where(r => text == "" || r.Client.LastName.Contains(text) || r.Client.FirstName.Contains(text) || r.Product.Name.Contains(text))
            .Where(r => !activeOnly || r.ReturnDate == null)
            .OrderBy(r => r.IssueDate)
            .ThenBy(r => r.RentalId)
            .ToListAsync();

        RentalsList.ItemsSource = rentals;
        CountLabel.Text = $"Усього записів: {rentals.Count}";
    }

    private async void OnFilterChanged(object? sender, EventArgs e) => await LoadAsync();

    private async void OnAddClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(RentalEditPage));

    private async void OnRentalSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Rental rental)
        {
            RentalsList.SelectedItem = null;
            await Shell.Current.GoToAsync($"{nameof(RentalEditPage)}?id={rental.RentalId}");
        }
    }
}
