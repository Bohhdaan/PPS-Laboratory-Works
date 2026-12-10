using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using RentalWeb.Models;

namespace RentalWeb.Tests;

public class ProductsAndRentalsApiTests : IDisposable
{
    private readonly TestApp _app = new();
    private readonly HttpClient _client;

    public ProductsAndRentalsApiTests()
    {
        _client = _app.CreateClient();
    }

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Products_GetAll_ReturnsFiveProducts()
    {
        var products = await _client.GetFromJsonAsync<List<Product>>("/api/products");

        Assert.Equal(5, products!.Count);
    }

    [Fact]
    public async Task Products_GetRentals_ReturnsWhoRentedProduct()
    {
        var rentals = await _client.GetFromJsonAsync<List<RentalDto>>("/api/products/1/rentals");

        Assert.Equal(4, rentals!.Count);
    }

    [Fact]
    public async Task Products_Post_ReturnsValidationProblem_WhenPriceIsNegative()
    {
        var product = new Product { Name = "Тест", Description = "Опис", Price = -5m, DailyRate = 0m };

        var response = await _client.PostAsJsonAsync("/api/products", product);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Contains("Price", problem!.Errors.Keys);
        Assert.Contains("DailyRate", problem.Errors.Keys);
    }

    [Fact]
    public async Task Products_CreateUpdateDelete_Works()
    {
        var product = new Product { Name = "Електросамокат Xiaomi 4", Description = "Запас ходу 35 км", Price = 15000.50m, DailyRate = 300m };

        var created = await _client.PostAsJsonAsync("/api/products", product);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var saved = await created.Content.ReadFromJsonAsync<Product>();

        saved!.DailyRate = 320m;
        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutAsJsonAsync($"/api/products/{saved.ProductId}", saved)).StatusCode);
        var updated = await _client.GetFromJsonAsync<Product>($"/api/products/{saved.ProductId}");
        Assert.Equal(320m, updated!.DailyRate);

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/products/{saved.ProductId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/products/{saved.ProductId}")).StatusCode);
    }

    [Fact]
    public async Task Rentals_GetAll_FiltersByClient()
    {
        var all = await _client.GetFromJsonAsync<List<RentalDto>>("/api/rentals");
        var byClient = await _client.GetFromJsonAsync<List<RentalDto>>("/api/rentals?clientId=1");
        var active = await _client.GetFromJsonAsync<List<RentalDto>>("/api/rentals?active=true");

        Assert.Equal(17, all!.Count);
        Assert.Equal(3, byClient!.Count);
        Assert.Equal(2, active!.Count);
    }

    [Fact]
    public async Task Rentals_GetById_ReturnsCalculatedCost()
    {
        var rental = await _client.GetFromJsonAsync<RentalDto>("/api/rentals/1");

        Assert.Equal("Перфоратор Bosch GBH 2-26", rental!.ProductName);
        Assert.Equal(3, rental.Days);
        Assert.Equal(750m, rental.Cost);
    }

    [Fact]
    public async Task Rentals_Post_ReturnsValidationProblem_WhenProductIsBusy()
    {
        var rental = new Rental { ClientId = 10, ProductId = 3, IssueDate = new DateOnly(2026, 3, 8), ReturnDate = new DateOnly(2026, 3, 12) };

        var response = await _client.PostAsJsonAsync("/api/rentals", rental);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Contains("ProductId", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Rentals_Post_ReturnsValidationProblem_WhenReturnIsBeforeIssue()
    {
        var rental = new Rental { ClientId = 10, ProductId = 3, IssueDate = new DateOnly(2027, 1, 10), ReturnDate = new DateOnly(2027, 1, 5) };

        var response = await _client.PostAsJsonAsync("/api/rentals", rental);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Contains("ReturnDate", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Rentals_CreateUpdateDelete_Works()
    {
        var rental = new Rental { ClientId = 10, ProductId = 3, IssueDate = new DateOnly(2026, 3, 10), ReturnDate = new DateOnly(2026, 3, 12) };

        var created = await _client.PostAsJsonAsync("/api/rentals", rental);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var dto = await created.Content.ReadFromJsonAsync<RentalDto>();
        Assert.Equal(400m, dto!.Cost);

        rental.RentalId = dto.RentalId;
        rental.ReturnDate = new DateOnly(2026, 3, 15);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutAsJsonAsync($"/api/rentals/{dto.RentalId}", rental)).StatusCode);
        var updated = await _client.GetFromJsonAsync<RentalDto>($"/api/rentals/{dto.RentalId}");
        Assert.Equal(5, updated!.Days);

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/rentals/{dto.RentalId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/rentals/{dto.RentalId}")).StatusCode);
    }

    [Fact]
    public async Task OpenApiDocument_DescribesAllResources()
    {
        var response = await _client.GetAsync("/openapi/v1.json");
        var document = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("/api/clients", document);
        Assert.Contains("/api/products", document);
        Assert.Contains("/api/rentals", document);
    }

    [Fact]
    public async Task RazorPage_ShowsClientsAsHtml()
    {
        var response = await _client.GetAsync("/Clients");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Шевченко", html);
    }
}
