using Microsoft.EntityFrameworkCore;
using RentalMaui.Data;
using RentalMaui.Models;
using RentalMaui.Services;

namespace RentalMaui.Pages;

public partial class RentalEditPage : ContentPage, IQueryAttributable
{
    private readonly IDbContextFactory<RentalContext> _dbFactory;
    private readonly RentalRules _rules;
    private List<Client> _clients = [];
    private List<Product> _products = [];
    private int _rentalId;

    public RentalEditPage(IDbContextFactory<RentalContext> dbFactory, RentalRules rules)
    {
        InitializeComponent();
        _dbFactory = dbFactory;
        _rules = rules;
    }

    private IDictionary<string, object> _query = new Dictionary<string, object>();
    private bool _loaded;

    // Параметри навігації: id (редагування) або clientId/productId (новий прокат з картки)
    public void ApplyQueryAttributes(IDictionary<string, object> query) => _query = query;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_loaded)
        {
            _loaded = true;
            await SafeDb.RunAsync(this, () => LoadAsync(_query));
        }
    }

    private async Task LoadAsync(IDictionary<string, object> query)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        _clients = await db.Clients.AsNoTracking().OrderBy(c => c.LastName).ThenBy(c => c.FirstName).ToListAsync();
        _products = await db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        ClientPicker.ItemsSource = _clients;
        ProductPicker.ItemsSource = _products;

        IssueDatePicker.Date = DateTime.Today;
        ReturnDatePicker.Date = DateTime.Today;

        if (TryGetInt(query, "id", out var id))
        {
            var rental = await db.Rentals.AsNoTracking().FirstOrDefaultAsync(r => r.RentalId == id);
            if (rental is null)
            {
                await DisplayAlertAsync("Помилка", "Запис прокату не знайдено.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            _rentalId = rental.RentalId;
            Title = $"Прокат №{rental.RentalId}";
            ClientPicker.SelectedIndex = _clients.FindIndex(c => c.ClientId == rental.ClientId);
            ProductPicker.SelectedIndex = _products.FindIndex(p => p.ProductId == rental.ProductId);
            IssueDatePicker.Date = rental.IssueDate.ToDateTime(TimeOnly.MinValue);
            ReturnedCheck.IsChecked = rental.ReturnDate is not null;
            if (rental.ReturnDate is DateOnly returnDate)
            {
                ReturnDatePicker.Date = returnDate.ToDateTime(TimeOnly.MinValue);
            }
            DeleteButton.IsVisible = true;
        }
        else
        {
            Title = "Оформлення прокату";
            if (TryGetInt(query, "clientId", out var clientId))
            {
                ClientPicker.SelectedIndex = _clients.FindIndex(c => c.ClientId == clientId);
            }
            if (TryGetInt(query, "productId", out var productId))
            {
                ProductPicker.SelectedIndex = _products.FindIndex(p => p.ProductId == productId);
            }
        }

        UpdateSummary();
    }

    private static bool TryGetInt(IDictionary<string, object> query, string key, out int value)
    {
        value = 0;
        return query.TryGetValue(key, out var raw) && int.TryParse(raw.ToString(), out value);
    }

    private Rental ReadForm() => new()
    {
        RentalId = _rentalId,
        ClientId = (ClientPicker.SelectedItem as Client)?.ClientId ?? 0,
        ProductId = (ProductPicker.SelectedItem as Product)?.ProductId ?? 0,
        IssueDate = DateOnly.FromDateTime(IssueDatePicker.Date ?? DateTime.Today),
        ReturnDate = ReturnedCheck.IsChecked ? DateOnly.FromDateTime(ReturnDatePicker.Date ?? DateTime.Today) : null
    };

    private void OnValuesChanged(object? sender, EventArgs e)
    {
        ReturnDatePicker.IsEnabled = ReturnedCheck.IsChecked;
        UpdateSummary();
    }

    // Попередній розрахунок кількості діб і суми
    private void UpdateSummary()
    {
        var rental = ReadForm();
        rental.Product = ProductPicker.SelectedItem as Product ?? null!;

        if (rental.Product is null)
        {
            SummaryLabel.Text = "Оберіть товар, щоб побачити вартість прокату.";
        }
        else if (rental.ReturnDate is null)
        {
            SummaryLabel.Text = $"Вартість за добу: {Format.Money(rental.Product.DailyRate)} грн. Товар ще не повернено.";
        }
        else
        {
            SummaryLabel.Text = $"Вартість за добу: {Format.Money(rental.Product.DailyRate)} грн · " +
                                $"діб: {rental.Days} · до сплати: {Format.Money(rental.Cost)} грн";
        }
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
        var rental = ReadForm();

        var errors = ModelValidator.Validate(rental);
        if (errors.Count == 0)
        {
            // Перевірка існування клієнта/товару та того, що товар вільний на вибраний період
            errors = (await _rules.CheckRentalAsync(rental)).Select(x => x.Message).ToList();
        }

        if (errors.Count > 0)
        {
            ErrorsLabel.Text = string.Join("\n", errors);
            ErrorsLabel.IsVisible = true;
            return;
        }

        await using var db = await _dbFactory.CreateDbContextAsync();
        if (rental.RentalId == 0)
        {
            db.Rentals.Add(rental);
        }
        else
        {
            db.Rentals.Update(rental);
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
        if (!await DisplayAlertAsync("Видалення", $"Видалити запис прокату №{_rentalId}?", "Видалити", "Скасувати"))
        {
            return;
        }

        await using var db = await _dbFactory.CreateDbContextAsync();
        if (await SafeDb.RunAsync(this, () => db.Rentals.Where(r => r.RentalId == _rentalId).ExecuteDeleteAsync()))
        {
            DataChangedMessage.Send();
            await Shell.Current.GoToAsync("..");
        }
    }
}
