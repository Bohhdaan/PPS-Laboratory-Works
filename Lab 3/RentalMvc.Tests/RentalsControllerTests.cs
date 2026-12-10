using Microsoft.AspNetCore.Mvc;
using RentalMvc.Controllers;
using RentalMvc.Models;

namespace RentalMvc.Tests;

public class RentalsControllerTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Index_ReturnsAllRentals()
    {
        using var context = _database.CreateContext();
        var controller = new RentalsController(context);

        var result = await controller.Index(null, null);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Rental>>(view.Model);
        Assert.Equal(17, model.Count());
    }

    [Fact]
    public async Task Index_FiltersRentalsByProduct()
    {
        using var context = _database.CreateContext();
        var controller = new RentalsController(context);

        var result = await controller.Index(null, 1);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Rental>>(view.Model);
        Assert.Equal(4, model.Count());
        Assert.All(model, r => Assert.Equal(1, r.ProductId));
    }

    [Fact]
    public async Task Create_AddsModelError_WhenProductIsAlreadyRented()
    {
        using var context = _database.CreateContext();
        var controller = new RentalsController(context);
        var rental = new Rental { ClientId = 10, ProductId = 3, IssueDate = new DateOnly(2026, 3, 8), ReturnDate = new DateOnly(2026, 3, 12) };

        var result = await controller.Create(rental);

        Assert.IsType<ViewResult>(result);
        Assert.True(controller.ModelState.ContainsKey(nameof(Rental.ProductId)));
        Assert.Equal(17, context.Rentals.Count());
    }

    [Fact]
    public async Task Create_SavesRental_WhenProductIsFree()
    {
        using var context = _database.CreateContext();
        var controller = TestDatabase.WithTempData(new RentalsController(context));
        var rental = new Rental { ClientId = 10, ProductId = 3, IssueDate = new DateOnly(2026, 3, 10), ReturnDate = new DateOnly(2026, 3, 12) };

        var result = await controller.Create(rental);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(18, context.Rentals.Count());
    }

    [Fact]
    public async Task Create_AddsModelError_WhenClientDoesNotExist()
    {
        using var context = _database.CreateContext();
        var controller = new RentalsController(context);
        var rental = new Rental { ClientId = 999, ProductId = 3, IssueDate = new DateOnly(2027, 1, 1) };

        var result = await controller.Create(rental);

        Assert.IsType<ViewResult>(result);
        Assert.True(controller.ModelState.ContainsKey(nameof(Rental.ClientId)));
    }

    [Fact]
    public async Task DeleteConfirmed_RemovesRental()
    {
        using var context = _database.CreateContext();
        var controller = TestDatabase.WithTempData(new RentalsController(context));

        var result = await controller.DeleteConfirmed(17);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(16, context.Rentals.Count());
    }

    [Fact]
    public async Task Details_ReturnsNotFound_WhenRentalDoesNotExist()
    {
        using var context = _database.CreateContext();
        var controller = new RentalsController(context);

        var result = await controller.Details(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
