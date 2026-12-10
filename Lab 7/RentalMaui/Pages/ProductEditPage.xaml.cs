using System.Globalization;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using RentalMaui.Data;
using RentalMaui.Models;
using RentalMaui.Services;

namespace RentalMaui.Pages;

public partial class ProductEditPage : ContentPage, IQueryAttributable, IRecipient<DataChangedMessage>
{
    private readonly IDbContextFactory<RentalContext> _dbFactory;
    private readonly RentalRules _rules;
    private Product _product = new();

    public ProductEditPage(IDbContextFactory<RentalContext> dbFactory, RentalRules rules)
    {
        InitializeComponent();
        _dbFactory = dbFactory;
        _rules = rules;
        WeakReferenceMessenger.Default.Register(this);
    }

    // Після оформлення прокату з картки історія прокатів оновлюється
    public async void Receive(DataChangedMessage message)
    {
        if (_product.ProductId == 0)
        {
            return;
        }

        await SafeDb.RunAsync(this, async () =>
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var rentals = await db.Rentals.AsNoTracking().Include(r => r.Client).Include(r => r.Product)
                .Where(r => r.ProductId == _product.ProductId).OrderBy(r => r.IssueDate).ToListAsync();
            RentalViews.Fill(HistoryList, rentals, showClient: true);
        });
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var value) || !int.TryParse(value.ToString(), out var id))
        {
            Title = "Новий товар";
            return;
        }

        await SafeDb.RunAsync(this, () => LoadAsync(id));
    }

    private async Task LoadAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var product = await db.Products
            .AsNoTracking()
            .Include(p => p.Rentals).ThenInclude(r => r.Client)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null)
        {
            await DisplayAlertAsync("Помилка", "Товар не знайдено.", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        _product = product;
        Title = product.Name;
        NameEntry.Text = product.Name;
        PriceEntry.Text = Format.Money(product.Price);
        DailyRateEntry.Text = Format.Money(product.DailyRate);
        DescriptionEditor.Text = product.Description;

        DeleteButton.IsVisible = true;
        NewRentalButton.IsVisible = true;
        HistorySection.IsVisible = true;
        RentalViews.Fill(HistoryList, product.Rentals.OrderBy(r => r.IssueDate), showClient: true);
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
        var errors = new List<string>();

        _product.Name = NameEntry.Text?.Trim() ?? "";
        _product.Description = DescriptionEditor.Text?.Trim() ?? "";
        _product.Price = ParseMoney(PriceEntry.Text, "Вартість має бути числом", errors);
        _product.DailyRate = ParseMoney(DailyRateEntry.Text, "Вартість за добу має бути числом", errors);

        errors.AddRange(ModelValidator.Validate(_product));
        if (errors.Count == 0)
        {
            errors = (await _rules.CheckProductAsync(_product)).Select(x => x.Message).ToList();
        }

        if (errors.Count > 0)
        {
            ErrorsLabel.Text = string.Join("\n", errors.Distinct());
            ErrorsLabel.IsVisible = true;
            return;
        }

        await using var db = await _dbFactory.CreateDbContextAsync();
        var toSave = new Product
        {
            ProductId = _product.ProductId,
            Name = _product.Name,
            Description = _product.Description,
            Price = _product.Price,
            DailyRate = _product.DailyRate
        };

        if (toSave.ProductId == 0)
        {
            db.Products.Add(toSave);
        }
        else
        {
            db.Products.Update(toSave);
        }

        if (await SafeDb.RunAsync(this, () => db.SaveChangesAsync()))
        {
            DataChangedMessage.Send();
            await Shell.Current.GoToAsync("..");
        }
    }

    // Приймає і крапку, і кому як десятковий роздільник
    private static decimal ParseMoney(string? text, string error, List<string> errors)
    {
        var normalized = (text ?? "").Trim().Replace(',', '.');
        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
        {
            return value;
        }

        errors.Add(error);
        return 0;
    }

    private async void OnDeleteClicked(object? sender, EventArgs e) => await SafeDb.RunAsync(this, DeleteAsync);

    private async Task DeleteAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (await db.Rentals.AnyAsync(r => r.ProductId == _product.ProductId))
        {
            await DisplayAlertAsync("Видалення неможливе",
                "Товар має записи прокату. Спочатку видаліть ці прокати.", "OK");
            return;
        }

        if (!await DisplayAlertAsync("Видалення", $"Видалити товар «{_product.Name}»?", "Видалити", "Скасувати"))
        {
            return;
        }

        if (await SafeDb.RunAsync(this, () => db.Products.Where(p => p.ProductId == _product.ProductId).ExecuteDeleteAsync()))
        {
            DataChangedMessage.Send();
            await Shell.Current.GoToAsync("..");
        }
    }

    private async void OnNewRentalClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync($"{nameof(RentalEditPage)}?productId={_product.ProductId}");
}
