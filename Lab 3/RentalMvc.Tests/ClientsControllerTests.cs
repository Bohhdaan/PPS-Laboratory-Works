using Microsoft.AspNetCore.Mvc;
using RentalMvc.Controllers;
using RentalMvc.Models;

namespace RentalMvc.Tests;

public class ClientsControllerTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private static Client NewClient() => new()
    {
        LastName = "Іваненко",
        FirstName = "Петро",
        MiddleName = "Олексійович",
        PassportSeries = "АБ",
        PassportNumber = "111222",
        City = "Чернівці",
        StreetAddress = "вул. Головна, 1",
        Phone = "+380501234000"
    };

    [Fact]
    public async Task Index_ReturnsViewWithAllClients()
    {
        using var context = _database.CreateContext();
        var controller = new ClientsController(context);

        var result = await controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Client>>(view.Model);
        Assert.Equal(10, model.Count());
    }

    [Fact]
    public async Task Details_ReturnsNotFound_WhenIdIsNull()
    {
        using var context = _database.CreateContext();
        var controller = new ClientsController(context);

        var result = await controller.Details(null);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_ReturnsNotFound_WhenClientDoesNotExist()
    {
        using var context = _database.CreateContext();
        var controller = new ClientsController(context);

        var result = await controller.Details(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Details_ReturnsClientWithRentals()
    {
        using var context = _database.CreateContext();
        var controller = new ClientsController(context);

        var result = await controller.Details(1);

        var view = Assert.IsType<ViewResult>(result);
        var client = Assert.IsType<Client>(view.Model);
        Assert.Equal("Шевченко", client.LastName);
        Assert.Equal(3, client.Rentals.Count);
    }

    [Fact]
    public async Task Create_ReturnsView_WhenModelStateIsInvalid()
    {
        using var context = _database.CreateContext();
        var controller = new ClientsController(context);
        controller.ModelState.AddModelError("LastName", "Вкажіть прізвище");

        var result = await controller.Create(NewClient());

        Assert.IsType<ViewResult>(result);
        Assert.Equal(10, context.Clients.Count());
    }

    [Fact]
    public async Task Create_SavesClientAndRedirects_WhenModelIsValid()
    {
        using var context = _database.CreateContext();
        var controller = TestDatabase.WithTempData(new ClientsController(context));

        var result = await controller.Create(NewClient());

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(ClientsController.Index), redirect.ActionName);
        Assert.Equal(11, context.Clients.Count());
    }

    [Fact]
    public async Task Create_AddsModelError_WhenPassportAlreadyExists()
    {
        using var context = _database.CreateContext();
        var controller = new ClientsController(context);
        var client = NewClient();
        client.PassportSeries = "КВ";
        client.PassportNumber = "482913";

        var result = await controller.Create(client);

        Assert.IsType<ViewResult>(result);
        Assert.True(controller.ModelState.ContainsKey(nameof(Client.PassportNumber)));
        Assert.Equal(10, context.Clients.Count());
    }

    [Fact]
    public async Task DeleteConfirmed_DoesNotDeleteClientWithRentals()
    {
        using var context = _database.CreateContext();
        var controller = new ClientsController(context);

        var result = await controller.DeleteConfirmed(1);

        Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
        Assert.Equal(10, context.Clients.Count());
    }

    [Fact]
    public async Task DeleteConfirmed_DeletesClientWithoutRentals()
    {
        using var context = _database.CreateContext();
        var controller = TestDatabase.WithTempData(new ClientsController(context));

        var result = await controller.DeleteConfirmed(10);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(9, context.Clients.Count());
    }
}
