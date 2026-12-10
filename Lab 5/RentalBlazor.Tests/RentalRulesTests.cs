using RentalBlazor.Models;
using RentalBlazor.Services;

namespace RentalBlazor.Tests;

public class RentalRulesTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly RentalRules _rules;

    public RentalRulesTests()
    {
        _rules = new RentalRules(_database);
    }

    public void Dispose() => _database.Dispose();

    [Fact]
    public void Database_ContainsSeedData()
    {
        using var db = _database.CreateDbContext();

        Assert.Equal(10, db.Clients.Count());
        Assert.Equal(5, db.Products.Count());
        Assert.Equal(17, db.Rentals.Count());
        Assert.Equal(5, db.Clients.Count(c => c.Rentals.Count >= 2));
    }

    [Fact]
    public async Task CheckClient_FindsDuplicatePassportAndPhone()
    {
        var client = new Client { PassportSeries = "КВ", PassportNumber = "482913", Phone = "+380501112233" };

        var errors = await _rules.CheckClientAsync(client);

        Assert.Contains(errors, e => e.Field == nameof(Client.PassportNumber));
        Assert.Contains(errors, e => e.Field == nameof(Client.Phone));
    }

    [Fact]
    public async Task CheckClient_AllowsClientToKeepOwnPassport()
    {
        using var db = _database.CreateDbContext();
        var client = db.Clients.Single(c => c.ClientId == 1);

        var errors = await _rules.CheckClientAsync(client);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task CheckProduct_FindsDuplicateName()
    {
        var product = new Product { Name = "Намет Tramp Lite Camp 4" };

        var errors = await _rules.CheckProductAsync(product);

        Assert.Single(errors);
        Assert.Equal(nameof(Product.Name), errors[0].Field);
    }

    [Fact]
    public async Task CheckRental_RejectsOverlappingPeriod()
    {
        var rental = new Rental { ClientId = 10, ProductId = 3, IssueDate = new DateOnly(2026, 3, 8), ReturnDate = new DateOnly(2026, 3, 12) };

        var errors = await _rules.CheckRentalAsync(rental);

        Assert.Contains(errors, e => e.Field == nameof(Rental.ProductId));
    }

    [Fact]
    public async Task CheckRental_RejectsProductThatIsNotReturned()
    {
        var rental = new Rental { ClientId = 10, ProductId = 1, IssueDate = new DateOnly(2026, 12, 8) };

        var errors = await _rules.CheckRentalAsync(rental);

        Assert.Contains(errors, e => e.Field == nameof(Rental.ProductId));
    }

    [Fact]
    public async Task CheckRental_AllowsNextDayAfterReturn()
    {
        var rental = new Rental { ClientId = 10, ProductId = 3, IssueDate = new DateOnly(2026, 3, 10), ReturnDate = new DateOnly(2026, 3, 12) };

        var errors = await _rules.CheckRentalAsync(rental);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task CheckRental_AllowsEditingRentalWithoutChangingPeriod()
    {
        using var db = _database.CreateDbContext();
        var rental = db.Rentals.Single(r => r.RentalId == 16);

        var errors = await _rules.CheckRentalAsync(rental);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task CheckRental_RejectsUnknownClient()
    {
        var rental = new Rental { ClientId = 999, ProductId = 3, IssueDate = new DateOnly(2027, 1, 1) };

        var errors = await _rules.CheckRentalAsync(rental);

        Assert.Contains(errors, e => e.Field == nameof(Rental.ClientId));
    }
}
