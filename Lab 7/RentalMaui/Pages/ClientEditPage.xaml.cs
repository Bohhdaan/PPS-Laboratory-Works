using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using RentalMaui.Data;
using RentalMaui.Models;
using RentalMaui.Services;

namespace RentalMaui.Pages;

public partial class ClientEditPage : ContentPage, IQueryAttributable, IRecipient<DataChangedMessage>
{
    private readonly IDbContextFactory<RentalContext> _dbFactory;
    private readonly RentalRules _rules;
    private Client _client = new();

    public ClientEditPage(IDbContextFactory<RentalContext> dbFactory, RentalRules rules)
    {
        InitializeComponent();
        _dbFactory = dbFactory;
        _rules = rules;
        WeakReferenceMessenger.Default.Register(this);
    }

    // Після оформлення прокату з картки історія прокатів оновлюється
    public async void Receive(DataChangedMessage message)
    {
        if (_client.ClientId == 0)
        {
            return;
        }

        await SafeDb.RunAsync(this, async () =>
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var rentals = await db.Rentals.AsNoTracking().Include(r => r.Product)
                .Where(r => r.ClientId == _client.ClientId).OrderBy(r => r.IssueDate).ToListAsync();
            RentalViews.Fill(HistoryList, rentals, showClient: false);
        });
    }

    // Отримує id клієнта з адреси навігації: ClientEditPage?id=5
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var value) || !int.TryParse(value.ToString(), out var id))
        {
            Title = "Новий клієнт";
            return;
        }

        await SafeDb.RunAsync(this, () => LoadAsync(id));
    }

    private async Task LoadAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var client = await db.Clients
            .AsNoTracking()
            .Include(c => c.Rentals).ThenInclude(r => r.Product)
            .FirstOrDefaultAsync(c => c.ClientId == id);

        if (client is null)
        {
            await DisplayAlertAsync("Помилка", "Клієнта не знайдено.", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        _client = client;
        Title = client.FullName;
        LastNameEntry.Text = client.LastName;
        FirstNameEntry.Text = client.FirstName;
        MiddleNameEntry.Text = client.MiddleName;
        PassportSeriesEntry.Text = client.PassportSeries;
        PassportNumberEntry.Text = client.PassportNumber;
        PhoneEntry.Text = client.Phone;
        CityEntry.Text = client.City;
        StreetAddressEntry.Text = client.StreetAddress;

        DeleteButton.IsVisible = true;
        NewRentalButton.IsVisible = true;
        HistorySection.IsVisible = true;
        RentalViews.Fill(HistoryList, client.Rentals.OrderBy(r => r.IssueDate), showClient: false);
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        // Кнопка вимикається на час збереження, щоб подвійне натискання не створило дубль
        SaveButton.IsEnabled = false;
        await SafeDb.RunAsync(this, SaveAsync);
        SaveButton.IsEnabled = true;
    }

    private async Task SaveAsync()
    {
        _client.LastName = LastNameEntry.Text?.Trim() ?? "";
        _client.FirstName = FirstNameEntry.Text?.Trim() ?? "";
        _client.MiddleName = MiddleNameEntry.Text?.Trim() ?? "";
        _client.PassportSeries = PassportSeriesEntry.Text?.Trim().ToUpper() ?? "";
        _client.PassportNumber = PassportNumberEntry.Text?.Trim() ?? "";
        _client.Phone = PhoneEntry.Text?.Trim() ?? "";
        _client.City = CityEntry.Text?.Trim() ?? "";
        _client.StreetAddress = StreetAddressEntry.Text?.Trim() ?? "";

        var errors = ModelValidator.Validate(_client);
        if (errors.Count == 0)
        {
            errors = (await _rules.CheckClientAsync(_client)).Select(x => x.Message).ToList();
        }

        if (errors.Count > 0)
        {
            ErrorsLabel.Text = string.Join("\n", errors);
            ErrorsLabel.IsVisible = true;
            return;
        }

        await using var db = await _dbFactory.CreateDbContextAsync();
        var isNew = _client.ClientId == 0;
        var toSave = new Client
        {
            ClientId = _client.ClientId,
            LastName = _client.LastName,
            FirstName = _client.FirstName,
            MiddleName = _client.MiddleName,
            PassportSeries = _client.PassportSeries,
            PassportNumber = _client.PassportNumber,
            Phone = _client.Phone,
            City = _client.City,
            StreetAddress = _client.StreetAddress
        };

        if (isNew)
        {
            db.Clients.Add(toSave);
        }
        else
        {
            db.Clients.Update(toSave);
        }

        if (await SafeDb.RunAsync(this, () => db.SaveChangesAsync()))
        {
            DataChangedMessage.Send();
            await Shell.Current.GoToAsync("..");
        }
    }

    private async void OnDeleteClicked(object? sender, EventArgs e) => await SafeDb.RunAsync(this, DeleteAsync);

    private async Task DeleteAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (await db.Rentals.AnyAsync(r => r.ClientId == _client.ClientId))
        {
            await DisplayAlertAsync("Видалення неможливе",
                "У клієнта є записи прокату. Спочатку видаліть його прокати.", "OK");
            return;
        }

        if (!await DisplayAlertAsync("Видалення", $"Видалити клієнта «{_client.FullName}»?", "Видалити", "Скасувати"))
        {
            return;
        }

        if (await SafeDb.RunAsync(this, () => db.Clients.Where(c => c.ClientId == _client.ClientId).ExecuteDeleteAsync()))
        {
            DataChangedMessage.Send();
            await Shell.Current.GoToAsync("..");
        }
    }

    private async void OnNewRentalClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync($"{nameof(RentalEditPage)}?clientId={_client.ClientId}");
}
