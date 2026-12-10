using Microsoft.EntityFrameworkCore;
using RentalBlazor.Data;
using RentalBlazor.Models;

namespace RentalBlazor.Services;

public record FieldError(string Field, string Message);

// Перевірки, які потребують бази даних (унікальність, існування, зайнятість товару)
public class RentalRules
{
    private readonly IDbContextFactory<RentalContext> _dbFactory;

    public RentalRules(IDbContextFactory<RentalContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<FieldError>> CheckClientAsync(Client client)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var errors = new List<FieldError>();

        if (await db.Clients.AnyAsync(c => c.ClientId != client.ClientId
                && c.PassportSeries == client.PassportSeries && c.PassportNumber == client.PassportNumber))
        {
            errors.Add(new(nameof(Client.PassportNumber), "Клієнт з таким паспортом уже існує"));
        }

        if (await db.Clients.AnyAsync(c => c.ClientId != client.ClientId && c.Phone == client.Phone))
        {
            errors.Add(new(nameof(Client.Phone), "Клієнт з таким телефоном уже існує"));
        }

        return errors;
    }

    public async Task<List<FieldError>> CheckProductAsync(Product product)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var errors = new List<FieldError>();

        if (await db.Products.AnyAsync(p => p.ProductId != product.ProductId && p.Name == product.Name))
        {
            errors.Add(new(nameof(Product.Name), "Товар з такою назвою вже існує"));
        }

        return errors;
    }

    public async Task<List<FieldError>> CheckRentalAsync(Rental rental)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var errors = new List<FieldError>();

        if (!await db.Clients.AnyAsync(c => c.ClientId == rental.ClientId))
        {
            errors.Add(new(nameof(Rental.ClientId), "Такого клієнта не існує"));
        }

        if (!await db.Products.AnyAsync(p => p.ProductId == rental.ProductId))
        {
            errors.Add(new(nameof(Rental.ProductId), "Такого товару не існує"));
            return errors;
        }

        // Товар існує в одному екземплярі, тому періоди прокату не можуть перетинатися
        var end = rental.ReturnDate ?? DateOnly.MaxValue;
        var busy = await db.Rentals.AnyAsync(r =>
            r.RentalId != rental.RentalId
            && r.ProductId == rental.ProductId
            && r.IssueDate <= end
            && rental.IssueDate <= (r.ReturnDate ?? DateOnly.MaxValue));

        if (busy)
        {
            errors.Add(new(nameof(Rental.ProductId), "Товар уже виданий у прокат на цей період"));
        }

        return errors;
    }
}
