using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using RentalOData.Data;
using RentalOData.Models;

namespace RentalOData.Services;

// Перевірки, які потребують бази даних; використовуються і в Razor Pages, і в API
public class RentalRules
{
    private readonly RentalContext _context;

    public RentalRules(RentalContext context)
    {
        _context = context;
    }

    public async Task CheckClientAsync(Client client, ModelStateDictionary modelState, string prefix = "")
    {
        if (await _context.Clients.AnyAsync(c => c.ClientId != client.ClientId
                && c.PassportSeries == client.PassportSeries && c.PassportNumber == client.PassportNumber))
        {
            modelState.AddModelError(Key(prefix, nameof(Client.PassportNumber)), "Клієнт з таким паспортом уже існує");
        }

        if (await _context.Clients.AnyAsync(c => c.ClientId != client.ClientId && c.Phone == client.Phone))
        {
            modelState.AddModelError(Key(prefix, nameof(Client.Phone)), "Клієнт з таким телефоном уже існує");
        }
    }

    public async Task CheckProductAsync(Product product, ModelStateDictionary modelState, string prefix = "")
    {
        if (await _context.Products.AnyAsync(p => p.ProductId != product.ProductId && p.Name == product.Name))
        {
            modelState.AddModelError(Key(prefix, nameof(Product.Name)), "Товар з такою назвою вже існує");
        }
    }

    public async Task CheckRentalAsync(Rental rental, ModelStateDictionary modelState, string prefix = "")
    {
        if (!await _context.Clients.AnyAsync(c => c.ClientId == rental.ClientId))
        {
            modelState.AddModelError(Key(prefix, nameof(Rental.ClientId)), "Такого клієнта не існує");
        }

        if (!await _context.Products.AnyAsync(p => p.ProductId == rental.ProductId))
        {
            modelState.AddModelError(Key(prefix, nameof(Rental.ProductId)), "Такого товару не існує");
            return;
        }

        // Товар існує в одному екземплярі, тому періоди прокату не можуть перетинатися
        var end = rental.ReturnDate ?? DateOnly.MaxValue;
        var busy = await _context.Rentals.AnyAsync(r =>
            r.RentalId != rental.RentalId
            && r.ProductId == rental.ProductId
            && r.IssueDate <= end
            && rental.IssueDate <= (r.ReturnDate ?? DateOnly.MaxValue));

        if (busy)
        {
            modelState.AddModelError(Key(prefix, nameof(Rental.ProductId)), "Товар уже виданий у прокат на цей період");
        }
    }

    public Task<bool> ClientHasRentalsAsync(int clientId) =>
        _context.Rentals.AnyAsync(r => r.ClientId == clientId);

    public Task<bool> ProductHasRentalsAsync(int productId) =>
        _context.Rentals.AnyAsync(r => r.ProductId == productId);

    private static string Key(string prefix, string field) =>
        string.IsNullOrEmpty(prefix) ? field : $"{prefix}.{field}";
}
