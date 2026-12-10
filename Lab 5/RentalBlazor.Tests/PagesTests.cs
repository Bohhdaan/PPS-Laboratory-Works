using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace RentalBlazor.Tests;

// Запускає застосунок у пам'яті й перевіряє HTML, який сервер віддає під час першого рендерингу сторінок
public class PagesTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"rental_blazor_pages_{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> _app;
    private readonly HttpClient _client;

    public PagesTests()
    {
        _app = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:RentalDb", $"Data Source={_path}"));
        _client = _app.CreateClient();
    }

    public void Dispose()
    {
        _app.Dispose();
        SqliteConnection.ClearAllPools();
        File.Delete(_path);
    }

    private async Task<string> GetHtmlAsync(string url)
    {
        var response = await _client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/clients")]
    [InlineData("/clients/create")]
    [InlineData("/clients/1")]
    [InlineData("/clients/1/edit")]
    [InlineData("/clients/10/delete")]
    [InlineData("/products")]
    [InlineData("/products/create")]
    [InlineData("/products/1")]
    [InlineData("/products/1/edit")]
    [InlineData("/products/1/delete")]
    [InlineData("/rentals")]
    [InlineData("/rentals/create")]
    [InlineData("/rentals/1")]
    [InlineData("/rentals/1/edit")]
    [InlineData("/rentals/1/delete")]
    public async Task Page_Opens(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task ClientsPage_ShowsSeedClients()
    {
        var html = await GetHtmlAsync("/clients");

        Assert.Contains("Шевченко Олександр Петрович", html);
        Assert.Contains("Усього клієнтів: 10", html);
    }

    [Fact]
    public async Task ClientDetails_ShowsRentalHistory()
    {
        var html = await GetHtmlAsync("/clients/1");

        Assert.Contains("Перфоратор Bosch GBH 2-26", html);
        Assert.Contains("750.00", html);
    }

    [Fact]
    public async Task ActiveRentals_ShowsOnlyNotReturned()
    {
        var html = await GetHtmlAsync("/rentals?active=true");

        Assert.Contains("Усього записів: 2", html);
    }

    [Fact]
    public async Task DeletePage_WarnsWhenClientHasRentals()
    {
        var html = await GetHtmlAsync("/clients/1/delete");

        Assert.Contains("видалити його не можна", html);
    }

    [Fact]
    public async Task MissingClient_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/clients/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
