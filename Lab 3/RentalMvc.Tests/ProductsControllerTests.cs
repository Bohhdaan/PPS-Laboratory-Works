using Microsoft.AspNetCore.Mvc;
using RentalMvc.Controllers;
using RentalMvc.Models;

namespace RentalMvc.Tests;

public class ProductsControllerTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Index_ReturnsViewWithAllProducts()
    {
        using var context = _database.CreateContext();
        var controller = new ProductsController(context);

        var result = await controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Product>>(view.Model);
        Assert.Equal(5, model.Count());
    }

    [Fact]
    public async Task Create_AddsModelError_WhenNameAlreadyExists()
    {
        using var context = _database.CreateContext();
        var controller = new ProductsController(context);
        var product = new Product
        {
            Name = "Велосипед Trek Marlin 5",
            Description = "Дубль",
            Price = 1000m,
            DailyRate = 100m
        };

        var result = await controller.Create(product);

        Assert.IsType<ViewResult>(result);
        Assert.True(controller.ModelState.ContainsKey(nameof(Product.Name)));
        Assert.Equal(5, context.Products.Count());
    }

    [Fact]
    public async Task DeleteConfirmed_DoesNotDeleteProductWithRentals()
    {
        using var context = _database.CreateContext();
        var controller = new ProductsController(context);

        var result = await controller.DeleteConfirmed(2);

        Assert.IsType<ViewResult>(result);
        Assert.Equal(5, context.Products.Count());
    }

    [Fact]
    public async Task Edit_ReturnsNotFound_WhenProductDoesNotExist()
    {
        using var context = _database.CreateContext();
        var controller = new ProductsController(context);

        var result = await controller.Edit(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
