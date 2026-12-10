using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using RentalWeb.Models;

namespace RentalWeb.Tests;

public class ClientsApiTests : IDisposable
{
    private readonly TestApp _app = new();
    private readonly HttpClient _client;

    public ClientsApiTests()
    {
        _client = _app.CreateClient();
    }

    public void Dispose() => _app.Dispose();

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
    public async Task GetAll_ReturnsTenClientsAsJson()
    {
        var response = await _client.GetAsync("/api/clients");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var clients = await response.Content.ReadFromJsonAsync<List<Client>>();
        Assert.Equal(10, clients!.Count);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundProblem_WhenClientDoesNotExist()
    {
        var response = await _client.GetAsync("/api/clients/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetRentals_ReturnsClientHistory()
    {
        var rentals = await _client.GetFromJsonAsync<List<RentalDto>>("/api/clients/1/rentals");

        Assert.Equal(3, rentals!.Count);
        Assert.All(rentals, r => Assert.Equal("Шевченко Олександр Петрович", r.ClientName));
    }

    [Fact]
    public async Task Post_CreatesClient_AndReturnsLocation()
    {
        var response = await _client.PostAsJsonAsync("/api/clients", NewClient());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await _client.GetFromJsonAsync<Client>(response.Headers.Location);
        Assert.Equal("Іваненко", created!.LastName);
        Assert.Equal(11, created.ClientId);
    }

    [Fact]
    public async Task Post_ReturnsValidationProblem_WhenPhoneIsInvalid()
    {
        var client = NewClient();
        client.Phone = "0671234567";

        var response = await _client.PostAsJsonAsync("/api/clients", client);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Contains("Phone", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Post_ReturnsValidationProblem_WhenPassportAlreadyExists()
    {
        var client = NewClient();
        client.PassportSeries = "КВ";
        client.PassportNumber = "482913";

        var response = await _client.PostAsJsonAsync("/api/clients", client);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Contains("PassportNumber", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Post_ReturnsUnsupportedMediaType_ForPlainText()
    {
        var content = new StringContent("Іваненко Петро", Encoding.UTF8, "text/plain");

        var response = await _client.PostAsync("/api/clients", content);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task Put_UpdatesClient()
    {
        var client = await _client.GetFromJsonAsync<Client>("/api/clients/2");
        client!.City = "Львів";

        var response = await _client.PutAsJsonAsync("/api/clients/2", client);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var updated = await _client.GetFromJsonAsync<Client>("/api/clients/2");
        Assert.Equal("Львів", updated!.City);
    }

    [Fact]
    public async Task Put_ReturnsBadRequest_WhenIdsDoNotMatch()
    {
        var client = await _client.GetFromJsonAsync<Client>("/api/clients/2");

        var response = await _client.PutAsJsonAsync("/api/clients/3", client);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsConflict_WhenClientHasRentals()
    {
        var response = await _client.DeleteAsync("/api/clients/1");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Delete_RemovesClientWithoutRentals()
    {
        var response = await _client.DeleteAsync("/api/clients/10");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/clients/10")).StatusCode);
    }

    [Fact]
    public async Task Options_ReturnsAllowedMethods()
    {
        var response = await _client.SendAsync(new HttpRequestMessage(HttpMethod.Options, "/api/clients/1"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(new[] { "GET", "PUT", "DELETE", "OPTIONS" }, response.Content.Headers.Allow);
    }
}
