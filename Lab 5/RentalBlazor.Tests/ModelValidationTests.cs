using System.ComponentModel.DataAnnotations;
using RentalBlazor.Models;

namespace RentalBlazor.Tests;

// Ті самі атрибути перевіряє DataAnnotationsValidator у формах Blazor
public class ModelValidationTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private static Client ValidClient() => new()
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
    public void Client_IsValid_WithCorrectData()
    {
        Assert.Empty(Validate(ValidClient()));
    }

    [Fact]
    public void Client_IsInvalid_WithWrongFormats()
    {
        var client = ValidClient();
        client.PassportSeries = "KB";
        client.PassportNumber = "12a456";
        client.Phone = "0671234567";
        client.City = "";

        var fields = Validate(client).SelectMany(r => r.MemberNames).ToList();

        Assert.Contains(nameof(Client.PassportSeries), fields);
        Assert.Contains(nameof(Client.PassportNumber), fields);
        Assert.Contains(nameof(Client.Phone), fields);
        Assert.Contains(nameof(Client.City), fields);
    }

    [Fact]
    public void Product_IsInvalid_WithNonPositivePrices()
    {
        var product = new Product { Name = "Тест", Description = "Опис", Price = -1m, DailyRate = 0m };

        var fields = Validate(product).SelectMany(r => r.MemberNames).ToList();

        Assert.Contains(nameof(Product.Price), fields);
        Assert.Contains(nameof(Product.DailyRate), fields);
    }

    [Fact]
    public void Rental_IsInvalid_WhenClientAndProductAreNotChosen()
    {
        var rental = new Rental { IssueDate = new DateOnly(2026, 12, 1) };

        var fields = Validate(rental).SelectMany(r => r.MemberNames).ToList();

        Assert.Contains(nameof(Rental.ClientId), fields);
        Assert.Contains(nameof(Rental.ProductId), fields);
    }

    [Fact]
    public void Rental_IsInvalid_WhenReturnIsBeforeIssue()
    {
        var rental = new Rental { ClientId = 1, ProductId = 1, IssueDate = new DateOnly(2026, 12, 10), ReturnDate = new DateOnly(2026, 12, 1) };

        var results = Validate(rental);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(Rental.ReturnDate)));
    }
}
